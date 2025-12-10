# Release Guide for FACTOVA World Clock

## Quick Release Process

### 1. Prepare Release

```bash
# Make sure all changes are committed
git status
git add .
git commit -m "Prepare for release v1.0.0"
git push origin master
```

### 2. Create and Push Tag

```bash
# Create a new tag (use semantic versioning)
git tag v1.0.0

# Push the tag to GitHub
git push origin v1.0.0
```

### 3. Automatic Release

GitHub Actions will automatically:
- ? Build the project for Release configuration
- ? Publish Windows x64 and x86 versions
- ? Create self-contained single-file executables
- ? Create ZIP archives
- ? Create a GitHub Release
- ? Upload build artifacts

### 4. Verify Release

1. Go to: https://github.com/jhs8581/FACTOVA_WorldClock/releases
2. Check that the new release appears
3. Download and test the packages

## Version Numbering

Use Semantic Versioning: `v{MAJOR}.{MINOR}.{PATCH}`

- **MAJOR**: Breaking changes
- **MINOR**: New features (backward compatible)
- **PATCH**: Bug fixes

Examples:
- `v1.0.0` - Initial release
- `v1.1.0` - Added new feature
- `v1.0.1` - Fixed bugs
- `v2.0.0` - Breaking changes

## Release Types

### Production Release
```bash
git tag v1.0.0
git push origin v1.0.0
```

### Pre-release (Beta)
```bash
git tag v1.0.0-beta.1
git push origin v1.0.0-beta.1
```

### Release Candidate
```bash
git tag v1.0.0-rc.1
git push origin v1.0.0-rc.1
```

## Delete a Tag (if needed)

```bash
# Delete local tag
git tag -d v1.0.0

# Delete remote tag
git push origin :refs/tags/v1.0.0
```

## Manual Release (if needed)

If you need to create a release manually:

```bash
# Build for Release
dotnet build --configuration Release

# Publish Windows x64
dotnet publish --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true --output ./publish/win-x64

# Publish Windows x86
dotnet publish --configuration Release --runtime win-x86 --self-contained true -p:PublishSingleFile=true --output ./publish/win-x86

# Create ZIP files
Compress-Archive -Path ./publish/win-x64/* -DestinationPath ./FACTOVA_WorldClock-win-x64.zip
Compress-Archive -Path ./publish/win-x86/* -DestinationPath ./FACTOVA_WorldClock-win-x86.zip
```

Then create a release manually on GitHub and upload the ZIP files.

## Troubleshooting

### Build Fails
- Check that .NET 8.0 SDK is installed
- Verify all NuGet packages are restored
- Check for compilation errors

### Release Not Created
- Verify tag format: `v*.*.* ` (e.g., v1.0.0)
- Check GitHub Actions logs
- Ensure GITHUB_TOKEN has write permissions

### Download Issues
- Verify ZIP files are not corrupted
- Check file sizes are reasonable
- Test on clean Windows installation

## Checklist Before Release

- [ ] All features tested locally
- [ ] All changes committed and pushed
- [ ] Version number updated in code (if applicable)
- [ ] README.md updated with new features
- [ ] CHANGELOG.md created/updated (optional)
- [ ] Tag created with correct version
- [ ] Tag pushed to GitHub
- [ ] GitHub Actions completed successfully
- [ ] Release artifacts downloaded and tested
- [ ] Release notes reviewed

## Post-Release

1. Announce the release
2. Update documentation if needed
3. Monitor for issues
4. Plan next release

## Example Release Commands

```bash
# Complete release workflow
git checkout master
git pull origin master

# Make your changes...
git add .
git commit -m "Add new timezone search feature"
git push origin master

# Create release
git tag v1.1.0
git push origin v1.1.0

# Wait for GitHub Actions to complete
# Check: https://github.com/jhs8581/FACTOVA_WorldClock/actions

# Verify release
# Check: https://github.com/jhs8581/FACTOVA_WorldClock/releases
```

## Support

For issues or questions:
- Create an issue: https://github.com/jhs8581/FACTOVA_WorldClock/issues
- Check existing releases: https://github.com/jhs8581/FACTOVA_WorldClock/releases
