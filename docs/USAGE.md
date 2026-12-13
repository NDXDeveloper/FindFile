🔝 Back to the [table of contents](../TOC.md)

# 📘 Using FindFile

**How to search with the program, page by page. The four editions have the same window:
everything below applies to all of them.**

---

## 📖 Contents

- [🚀 A first search](#-a-first-search)
- [🔤 Name & Location](#-name--location)
- [📅 Date & Time](#-date--time)
- [📏 Size & Attributes](#-size--attributes)
- [🚦 Filters](#-filters)
- [🧵 Threaded Search](#-threaded-search)
- [📊 The list of results](#-the-list-of-results)
- [⌨ Keyboard](#-keyboard)

---

## 🚀 A first search

1. Type a file name in **File Name**, for instance `*.txt`.
2. Type a folder in **Location**, for instance `C:\Projects`, or choose it with the **...** button.
3. Click **Find**.

The files appear in the list while the search runs, and the status bar shows the folder
which is being read. **Stop** cancels the search and keeps what was found. At the end,
the status bar tells how many folders were searched, how many files were found and how
long it took.

![Main window](images/findfile-main.png)

The criteria of all the pages apply together: a file is listed when it satisfies every
one of them.

---

## 🔤 Name & Location

### File Name

One or several file masks, separated by semicolons: `*.pas;*.lpr;readme.*`

| Wildcard | Meaning |
| --- | --- |
| `*` | Any run of characters, even empty |
| `?` | Exactly one character |

The case of the letters does not matter. An empty box means all the files (`*.*`).

### Location

One or several folders, separated by semicolons: `C:\Projects;D:\Archives`

The **...** button opens a folder dialog and adds the chosen folder to the box, unless it
is already there.

**Include subfolders** searches the folders below each location too. It is checked by
default.

A location can carry its own rule, written in front of the folder:

| Written as | Effect |
| --- | --- |
| `>C:\Data` | Subfolders are searched for this folder, whatever the check box says |
| `<C:\Data` | Subfolders are not searched for this folder |
| `2>C:\Data` | The folder and one level of subfolders (the folder itself is level 1) |
| `2-3>C:\Data` | Only the levels 2 and 3: not the files of the folder itself |

### Content

The text to find **inside** the files. Leave the box empty to search by name only.

| Option | Effect |
| --- | --- |
| **Excluded** | Lists the files which do **not** contain the text |
| **Whole Word** | The text must not be a part of a longer word |
| **Case Sensitive** | Upper and lower case letters are different |

The files are read as ANSI, UTF-8 or UTF-16 text. A search by content reads every file
which satisfies the other criteria: narrow the names and the folders to keep it fast.

---

## 📅 Date & Time

Three pages, **Created**, **Modified** and **Accessed**, with the same four limits each.
A limit is used only when its box is checked.

| Box | Keeps the files whose date is |
| --- | --- |
| **Before Date** | On this day or earlier |
| **Before Time** | At this time or earlier |
| **After Date** | On this day or later |
| **After Time** | At this time or later |

A date and a time checked together make one precise moment. A time checked alone is a
time of the day, whatever the day: files modified after 18:00, for instance.

![Date & Time page](images/findfile-date-time.png)

---

## 📏 Size & Attributes

### Size

**At Least** and **At Most** give the smallest and the largest size, in the unit chosen
beside each number: Bytes, KB, MB or GB. Zero means no limit.

### Attributes

Each box has three states:

| State of the box | Meaning |
| --- | --- |
| Checked | The file must have this attribute |
| Unchecked | The file must not have this attribute |
| Filled | The attribute is ignored |

When the program starts, **System**, **Hidden** and **Directory** are unchecked, and all
the others are ignored. This means that, by default:

- the hidden and the system files are not listed, and the hidden and the system folders
  are not searched;
- the folders themselves are not listed, only files.

To search everything, set **System** and **Hidden** to the filled state. To list the
folders too, set **Directory** to the filled state; check it to list folders only.

![Size & Attributes page](images/findfile-size-attributes.png)

---

## 🚦 Filters

Filters accept or reject files according to their **full path**: folder and name. Type
one mask per line, with the same wildcards as the file names.

- A line is an **exclusion** filter: a file which matches it is rejected.
- A line which begins with `>` is an **inclusion** filter: a file which matches it is
  accepted at once.

The lines are examined from the first to the last, and the first one which matches
decides. A file which matches no line is accepted.

```
>*\src\vendor\keep\*
*\src\vendor\*
*\obj\*
*.tmp
```

With these four lines, the temporary files and everything under an `obj` or a
`src\vendor` folder are left out, except what is under `src\vendor\keep`.

![Filters page](images/findfile-filters.png)

---

## 🧵 Threaded Search

| Box | The search runs |
| --- | --- |
| Checked (default) | In a background thread |
| Unchecked | In the thread of the window |

In both cases the window stays usable during the search, and **Stop** works. The box
cannot be changed while a search is running.

---

## 📊 The list of results

The list has four columns: **Name**, **Location**, **Size** and **Modified**, and shows
the system icon of each file.

- **Sort**: click the header of a column; click it again to reverse the order. The size
  and the date are compared as numbers, not as text. The list cannot be sorted while a
  search is running.
- **Open a file**: double-click it, or right-click and choose **Open**.
- **Show a file in the Explorer**: right-click and choose **Open File Location**.
- **Export List to CSV...**: writes the list, in the order shown, to a CSV file. The
  file is UTF-8 text with the list separator of Windows, so that Excel opens it
  directly. Its columns are Name, Location, Size (bytes) and Modified, the date being
  written as `yyyy-mm-dd hh:mm:ss`.
- **Copy List to Clipboard**: copies the same lines, separated by tabs, ready to be
  pasted in a spreadsheet.

---

## ⌨ Keyboard

| Key | Action |
| --- | --- |
| `Enter` | Starts the search (**Find** is the default button) |
| `Esc` | Cancels the search which is running (same as **Stop**) |
| `F5` | Starts the search again |
| `Alt` + underlined letter | Goes to the box or the button whose label shows this letter |

---

🔝 Back to the [table of contents](../TOC.md) · [Using the search engine in your own project](COMPONENT.md) ⏭
