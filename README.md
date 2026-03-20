# eBook Reader (WPF Desktop App)

Desktop eBook reader application built with C# and WPF.
This project includes PDF rendering, bookmark management, and AWS-based backend integration for storage and data handling.

---

## Overview

This application allows users to open and read PDF-based eBooks through a desktop interface.
It supports bookmarking and integrates with AWS services for file storage and user-related data management.

---

## Features

* Open and view PDF files
* Page navigation (next / previous)
* Bookmark support (save and revisit pages)
* AWS S3 integration for file storage
* AWS DynamoDB integration for data management
* Clean desktop UI using WPF

---

## Tech Stack

* C# / .NET (WPF)
* Syncfusion PDF Viewer
* AWS S3
* AWS DynamoDB
* AWS SDK for .NET

---

## Project Structure

```
ebook_reader
├── Images
├── App.xaml
├── App.xaml.cs
├── AssemblyInfo.cs
├── Book.cs
├── BookShelf.xaml
├── BookShelf.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── Reading.xaml
├── Reading.xaml.cs
├── User.cs
├── ebook_reader.csproj
└── ebook_reader.sln
```

---

## Run the Project

1. Open the solution in Visual Studio
2. Restore NuGet packages
3. Build and run

---

## Notes

* AWS credentials are excluded for security reasons
* Configure credentials via environment variables or AWS configuration if needed

---

## Future Improvements

* Highlight / annotation features
* Improved UI/UX
* Enhanced data synchronization

---

## Author

Built as a desktop application project using C# and WPF.
