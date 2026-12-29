# ResumeStudio

[فارسی](README.md) | **English**

A Windows desktop app to build a beautiful right-to-left HTML resume.
Edit the resume in the app, add or remove sections, add photos and videos, and export HTML at the end.

## Online sample

See a ready sample resume at:

**https://mahdifeiz.github.io/ResumeStudio/**

This sample is made with this app and has a **QR code button**. Click it to show the QR code of this page URL.

## Features

- Bilingual user interface (Persian and English) with a language button in the top bar; all menus, tabs, labels, messages and file dialogs change with the language
- Full resume editing: personal info, contact info, about me, skills, work history, education, certificates, publications and languages
- Show or hide each section in the output, and change the order and title of sections
- Save and open a project with the `.resume.json` extension for later edits
- Profile photo and a gallery section to add **images** and **videos** (from a file or a web link)
- Multi-line title and description for each image or video
- Popup view of images on click (with the description, and more zoom on a second click)
- Responsive HTML output with dark and light theme, Vazirmatn font, section navigation and a print / PDF button
- Default page theme in the «ظاهر و پانویس» (Appearance & Footer) tab with the «تم صفحه» (Page theme) option (dark or light); visitors can also change the theme with the button at the top of the page
- Output ready to upload to a host: `resume.html` together with the `assets` folder next to it
- «کیوآرکد» (QR code) button in the output: when the page opens on `http` or `https`, it reads the page URL from the browser and shows its QR code (not shown in local preview)
- Main color and footer text can be changed
- Command-line mode to build the sample and export without opening a window

## Requirements

- Windows with .NET Framework 4.0 or later
- To build: `csc.exe` with .NET Framework, or Visual Studio / MSBuild

## Build

The fastest way is to run `build.cmd`:

```bat
build.cmd
```

The output is created as `ResumeStudio.exe` next to this file.
You can also open the project with Visual Studio or build it with MSBuild:

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe ResumeStudio.csproj /p:Configuration=Release
```

## Run

```bat
ResumeStudio.exe
```

Or to open a project directly:

```bat
ResumeStudio.exe sample\resume.resume.json
```

## Upload the output to a host

When you click "HTML export" in the app, the `resume.html` file is created.
Images and videos whose "embed" option is off (the default) are copied to the `assets` folder next to the HTML file.

To publish on a host, upload these two items together:

```
resume.html
assets/
```

If you do not want to upload a separate folder, turn on "Embed files in HTML" so the files are stored as base64 inside the HTML (not good for large videos).

### QR code: how to use

The "QR code" button is in the HTML output. This button shows the URL of this page. To use it:

1. Build the resume in the app and export the HTML.
2. Put the `resume.html` file on a host or GitHub Pages so it has an `http` or `https` URL.
3. Open the page in a browser. The "QR code" button appears in the top bar.
4. Click the button. The QR code of the page URL is shown. You can open the same URL on a phone.

Notes:

- The QR code button only works on `http` or `https`. It is not shown in local preview (`file://`).
- The QR code is made from the URL of the same page. If the domain or repository name changes, the QR code updates by itself. You do not need to export again.
- No external service is needed to make the QR code. The browser makes it.

### GitHub Pages (ready in this repository)

The sample output is already in the `docs` folder:

```
docs/
  index.html      sample resume output (same as sample/resume.html)
```

To turn on the site on GitHub Pages:

1. Go to the repository on GitHub: **Settings > Pages**.
2. In **Build and deployment**, choose **Deploy from a branch**.
3. Choose branch `main` and folder `/docs`, then click **Save**.
4. After a minute or two, the page is live at:

```
https://mahdifeiz.github.io/ResumeStudio/
```

To update the site after you change the resume, export the HTML and replace `docs/index.html` with it (if you have an `assets` folder, put it in `docs` too).

When the page opens from this URL, the "QR code" button appears in the top bar and the QR code shows this URL. So if you change the repository name or domain later, the QR code updates by itself and you do not need to export again.

If you have a custom domain, set it in the same Pages section; the QR code shows that domain.

## Command-line mode

```bat
ResumeStudio.exe --sample out.resume.json
ResumeStudio.exe --export project.resume.json resume.html
```

## Project structure

```
ResumeStudio.csproj        MSBuild project (.NET Framework 4.0)
build.cmd                  quick build with csc.exe
src/
  Program.cs               entry point and command-line mode
  Model.cs                 data model, JSON read/write, sample data
  Lang.cs                  translation table and UI language functions
  Json.cs                  JSON reader and writer
  HtmlGenerator.cs         builds the HTML, CSS and JavaScript output
  MainForm.cs              app logic and events
  MainForm.Designer.cs     form design (editable in Visual Studio Designer)
sample/
  resume.resume.json       sample project
  resume.html              sample output
docs/
  index.html               sample output for GitHub Pages
```

## Recent changes

- The «تم صفحه» (Page theme) option was added to the «ظاهر و پانویس» (Appearance & Footer) tab. Use it to set the default theme of the output to dark or light.
- The page theme did not apply before; this is fixed. Earlier, the choice a visitor saved in the browser blocked the new theme. Now the saved visitor choice depends on the default theme of the project.
- The "QR code" button was added to the HTML output.
- The user interface is now bilingual (Persian and English). Change it with the language button in the top bar.
- Code comments are now in Persian.
- The mobile navigation bar was fixed.
- The sample page is ready on GitHub Pages: https://mahdifeiz.github.io/ResumeStudio/

## License

MIT — see the [LICENSE](LICENSE) file.
