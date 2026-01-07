# Instructions for Creating GitHub Issues

This directory contains tools to automatically create GitHub issues from the BACKLOG.md file.

## Option 1: Using Python Script (Recommended)

### Prerequisites
- Python 3.6+
- requests library

### Installation
```bash
pip install requests
```

### Usage

1. **Create a GitHub Personal Access Token**
   - Go to https://github.com/settings/tokens
   - Click "Generate new token" → "Generate new token (classic)"
   - Give it a name like "Matth Issue Creator"
   - Select scope: `public_repo` (or `repo` for private repos)
   - Click "Generate token"
   - **Copy the token** (you won't be able to see it again!)

2. **Dry run** (recommended first step)
   ```bash
   python3 create_issues.py YOUR_TOKEN_HERE --dry-run
   ```
   This will show you what issues would be created without actually creating them.

3. **Create the issues**
   ```bash
   python3 create_issues.py YOUR_TOKEN_HERE
   ```
   This will prompt for confirmation before creating issues.

## Option 2: Using Shell Script with curl

### Usage

1. Create GitHub token (same as above)

2. Run the shell script:
   ```bash
   export GITHUB_TOKEN=your_token_here
   export GITHUB_REPO=minsley/Matth
   ./create_issues.sh
   ```

## Option 3: Manual Creation

If automated creation doesn't work, you can manually create issues by copying from BACKLOG.md:

1. Go to https://github.com/minsley/Matth/issues/new
2. Copy the issue title from BACKLOG.md
3. Copy the issue body (description + tasks)
4. Add the labels mentioned in the issue
5. Click "Submit new issue"
6. Repeat for each of the 26 issues

## Troubleshooting

### "requests library not installed"
```bash
pip install requests
# or
pip3 install requests
```

### "Authentication failed" (401)
- Your token may be invalid or expired
- Make sure you selected the correct scope (repo or public_repo)
- Try creating a new token

### "Not found" (404)
- Check that the repository name is correct (minsley/Matth)
- Make sure your token has access to this repository

### Rate limiting
If you hit rate limits, wait a few minutes and try again. The script creates issues sequentially to avoid hitting rate limits too aggressively.

## After Creating Issues

Once issues are created:

1. Review them on GitHub
2. Add milestones if desired
3. Assign issues to team members
4. Organize into a project board
5. Prioritize using labels (high-priority, medium-priority, low-priority)
6. Link related issues together

## Cleaning Up

After successfully creating issues, you can delete:
- `create_issues.py`
- `create_issues.sh`
- `CREATE_ISSUES_INSTRUCTIONS.md`
- Optionally keep `BACKLOG.md` for reference

Or keep them in case you need to create additional issues in the future.
