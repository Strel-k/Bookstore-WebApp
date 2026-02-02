@echo off
echo Adding Entity Framework migration for enhanced features...
dotnet ef migrations add EnhancedFeatures --context AppDbContext

echo Updating database...
dotnet ef database update --context AppDbContext

echo Migration completed!
pause