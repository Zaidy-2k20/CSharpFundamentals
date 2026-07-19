# CSharp Fundamentals

This repository contains my C# Fundamentals practice programs created while learning the C# programming language.

The project includes examples of:

- Variables and Constants
- Type Conversions
- Operators
- Classes
- Structs
- Arrays
- Strings
- StringBuilder
- Enums
- Reference Types and Value Types
- Conditional Statements
- if/Else
- Switch/Case
- For Loops
- Foreach Loops
- While Loops
- Random Class
- Arrays and Lists
- DateTime
- TimeSpan
- Working with Text
- System.IO Namespace
- File and FileInfo
- Directory and DirectoryInfo
- Path
- And many other C# fundamentals.

---

# Project Structure

```
CSharpFundamentals
│
├── HelloWorld.slnx
│
└── HelloWorld
    ├── Math
    ├── Properties
    ├── Program.cs
    ├── Person.cs
    ├── Calculator.cs
    ├── Season.cs
    ├── StringUtility.cs
    ├── App.config
    └── HelloWorld.csproj
```

---

# GitHub Upload Process (First Time Setup)

This section explains how this project was uploaded to GitHub for the first time.

## Step 1 - Create a GitHub Repository

Create a new repository on GitHub.

Repository Name:

```
CSharpFundamentals
```

Do **NOT** initialize the repository with:

- README
- .gitignore
- License

because the project already exists locally.

---

## Step 2 - Open Terminal

Navigate to the solution folder.

Example:

```powershell
cd C:\Projects\CSharpFundamentals\HelloWorld
```

---

## Step 3 - Verify Git Installation

```powershell
git --version
```

Example:

```text
git version 2.45.1.windows.1
```

---

## Step 4 - Initialize Git

```powershell
git init
```

This creates a hidden `.git` folder.

---

## Step 5 - Create a .gitignore File

Create a file named:

```
.gitignore
```

Add the following content:

```gitignore
# Build folders
bin/
obj/

# Visual Studio
.vs/

# User-specific files
*.user
*.suo
```

---

## Step 6 - Check Git Status

```powershell
git status
```

This displays the current state of the repository.

---

## Step 7 - Stage All Files

```powershell
git add .
```

This stages all files for the next commit.

---

## Step 8 - Commit

```powershell
git commit -m "Initial Commit - commented code"
```

This creates the first snapshot of the project.

---

## Step 9 - Rename Branch

```powershell
git branch -M main
```

GitHub uses **main** as the default branch.

---

## Step 10 - Connect Local Repository to GitHub

```powershell
git remote add origin https://github.com/Zaidy-2k20/CSharpFundamentals.git
```

Verify:

```powershell
git remote -v
```

Output:

```
origin  https://github.com/Zaidy-2k20/CSharpFundamentals.git (fetch)
origin  https://github.com/Zaidy-2k20/CSharpFundamentals.git (push)
```

---

## Step 11 - Push to GitHub

```powershell
git push -u origin main
```

This uploads the project to GitHub.

---

# Daily Git Workflow

Once the repository has been created and connected to GitHub, the normal workflow becomes very simple.

## Check Status

```powershell
git status
```

---

## Stage Changes

```powershell
git add .
```

---

## Commit Changes

```powershell
git commit -m "Describe your changes"
```

Example:

```powershell
git commit -m "Added File Handling examples"
```

---

## Push Changes

```powershell
git push
```

---

# Important Git Commands

| Command | Description |
|----------|-------------|
| `git init` | Initialize a Git repository |
| `git status` | Show repository status |
| `git add .` | Stage all changes |
| `git commit -m "message"` | Save a snapshot |
| `git branch -M main` | Rename branch to main |
| `git remote -v` | View remote repository |
| `git push` | Upload commits to GitHub |
| `git pull` | Download latest changes from GitHub |
| `git clone <url>` | Clone a repository |
| `git log` | Show commit history |

---

# Notes

- The `References` folder visible in Visual Studio is a **virtual node**.
- It is not a physical folder.
- Git only uploads files and folders that physically exist in the project directory.
- The `.gitignore` file prevents unnecessary files such as `bin`, `obj`, and `.vs` from being uploaded.

---

# Author

**Mohd Zaid**

GitHub:
https://github.com/Zaidy-2k20
