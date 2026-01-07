#!/usr/bin/env python3
"""
Script to create GitHub issues from the BACKLOG.md file.
Usage: python3 create_issues.py <github_token>

Requires: requests library (pip install requests)
"""

import sys
import re
import os
from typing import List, Dict, Optional

try:
    import requests
except ImportError:
    print("Error: requests library not installed")
    print("Install with: pip install requests")
    sys.exit(1)


def parse_issue(content: str) -> Optional[Dict]:
    """Parse an issue section from markdown"""
    # Extract title
    title_match = re.search(r'^### Issue \d+: (.+)$', content, re.MULTILINE)
    if not title_match:
        return None

    title = title_match.group(1).strip()

    # Extract labels
    labels_match = re.search(r'\*\*Labels:\*\* (.+)$', content, re.MULTILINE)
    labels = []
    if labels_match:
        labels = [l.strip() for l in labels_match.group(1).split(',')]

    # Extract description (everything after **Description:** until next --- or end)
    desc_match = re.search(r'\*\*Description:\*\*(.+?)(?=\n---|\Z)', content, re.DOTALL)
    if desc_match:
        description = desc_match.group(1).strip()
    else:
        # If no explicit description, use everything after labels
        desc_start = labels_match.end() if labels_match else title_match.end()
        description = content[desc_start:].strip()

    return {
        'title': title,
        'body': description,
        'labels': labels
    }


def parse_backlog(filename: str) -> List[Dict]:
    """Parse all issues from BACKLOG.md"""
    with open(filename, 'r') as f:
        content = f.read()

    # Split by issue headers
    issue_pattern = r'### Issue \d+:'
    parts = re.split(f'({issue_pattern})', content)

    issues = []
    for i in range(1, len(parts), 2):
        if i + 1 < len(parts):
            issue_content = parts[i] + parts[i + 1]
        else:
            issue_content = parts[i]

        # Stop at the separator or next major section
        issue_content = issue_content.split('\n## ')[0]
        issue_content = issue_content.split('\n---\n')[0]

        issue = parse_issue(issue_content)
        if issue:
            issues.append(issue)

    return issues


def create_github_issue(repo: str, token: str, issue_data: Dict) -> bool:
    """Create a GitHub issue"""
    url = f'https://api.github.com/repos/{repo}/issues'
    headers = {
        'Authorization': f'token {token}',
        'Accept': 'application/vnd.github.v3+json'
    }

    response = requests.post(url, json=issue_data, headers=headers)

    if response.status_code == 201:
        issue_url = response.json()['html_url']
        print(f"✓ Created: {issue_data['title']}")
        print(f"  URL: {issue_url}")
        return True
    else:
        print(f"✗ Failed: {issue_data['title']}")
        print(f"  Status: {response.status_code}")
        print(f"  Error: {response.text}")
        return False


def main():
    if len(sys.argv) < 2:
        print("Usage: python3 create_issues.py <github_token> [--dry-run]")
        print("\nYou need to provide a GitHub personal access token with 'repo' scope")
        print("Create one at: https://github.com/settings/tokens")
        sys.exit(1)

    token = sys.argv[1]
    dry_run = '--dry-run' in sys.argv

    # Get repository from git remote
    repo = None
    try:
        import subprocess
        result = subprocess.run(['git', 'remote', 'get-url', 'origin'],
                              capture_output=True, text=True, check=True)
        remote_url = result.stdout.strip()

        # Parse repo from URL (handles both HTTP and SSH)
        match = re.search(r'github\.com[:/](.+?)(?:\.git)?$', remote_url)
        if not match:
            # Try local proxy format
            match = re.search(r'/git/(.+?)(?:\.git)?$', remote_url)

        if match:
            repo = match.group(1)
            print(f"Repository: {repo}\n")
    except Exception as e:
        print(f"Warning: Could not detect repository from git remote: {e}")

    if not repo:
        repo = input("Enter repository (format: owner/repo): ").strip()

    # Parse issues from BACKLOG.md
    backlog_file = 'BACKLOG.md'
    if not os.path.exists(backlog_file):
        print(f"Error: {backlog_file} not found")
        sys.exit(1)

    print(f"Parsing {backlog_file}...\n")
    issues = parse_backlog(backlog_file)
    print(f"Found {len(issues)} issues to create\n")

    if dry_run:
        print("DRY RUN - No issues will be created\n")
        for i, issue in enumerate(issues, 1):
            print(f"{i}. {issue['title']}")
            print(f"   Labels: {', '.join(issue['labels'])}")
            print(f"   Body length: {len(issue['body'])} chars\n")
        return

    # Confirm
    response = input(f"Create {len(issues)} issues in {repo}? (yes/no): ")
    if response.lower() not in ['yes', 'y']:
        print("Cancelled")
        return

    # Create issues
    print("\nCreating issues...\n")
    success_count = 0
    failed_count = 0

    for issue in issues:
        if create_github_issue(repo, token, issue):
            success_count += 1
        else:
            failed_count += 1
        print()  # Blank line between issues

    print(f"\n{'='*60}")
    print(f"Summary:")
    print(f"  Created: {success_count}")
    print(f"  Failed:  {failed_count}")
    print(f"  Total:   {len(issues)}")
    print(f"{'='*60}")


if __name__ == '__main__':
    main()
