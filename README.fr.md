# 🔎 FindFile

![Licence](https://img.shields.io/badge/Licence-MIT-blue.svg)  
![Plateforme](https://img.shields.io/badge/Plateforme-Windows-0078D6.svg)  
![VB.NET](https://img.shields.io/badge/VB.NET-.NET%20Framework%204.7.2%20%7C%20.NET%2010-512BD4.svg)  
![C#](https://img.shields.io/badge/C%23-.NET%2010-239120.svg)  
![Free Pascal](https://img.shields.io/badge/Free%20Pascal-Lazarus-orange.svg)  
![Version](https://img.shields.io/badge/Version-1.0-green.svg)  
![Documentation](https://img.shields.io/badge/Docs-English%20%7C%20Fran%C3%A7ais-lightgrey.svg)

**Un outil de recherche de fichiers pour Windows, par nom, contenu, date, taille et attributs, avec le composant de recherche qui le fait fonctionner. Un seul programme, quatre éditions : VB.NET pour le .NET Framework 4.7.2, VB.NET et C# pour .NET 10, et Free Pascal avec Lazarus.**

🇬🇧 [English](README.md) · 🇫🇷 **Français**

![Fenêtre principale de FindFile](docs/images/findfile-main.png)

---

## 📖 Table des matières

- [📋 À propos](#-à-propos)
- [✨ Fonctionnalités](#-fonctionnalités)
- [🧩 Les quatre éditions](#-les-quatre-éditions)
- [🚀 Démarrage rapide](#-démarrage-rapide)
- [📁 Structure du projet](#-structure-du-projet)
- [🔧 Utiliser le moteur de recherche dans votre projet](#-utiliser-le-moteur-de-recherche-dans-votre-projet)
- [📦 Installeurs](#-installeurs)
- [📚 Documentation](#-documentation)
- [❓ FAQ](#-faq)
- [📝 Licence](#-licence)
- [👤 Auteur](#-auteur)
- [🙏 Remerciements](#-remerciements)

---

## 📋 À propos

**FindFile** recherche des fichiers sur les disques d'un ordinateur Windows. Il lit les
dossiers directement avec l'API de Windows, ce qui le rend rapide, et il combine de
nombreux critères : masques de noms, texte contenu dans les fichiers, dates, taille,
attributs, et filtres sur le chemin complet.

C'est un portage de **TFindFile v4.12**, un composant Delphi écrit par
Kambiz R. Khojasteh, et de son programme de démonstration. Ce dépôt contient le portage
**quatre fois**, sous la forme de quatre éditions indépendantes du même programme :

- 🟣 **VB.NET, .NET Framework 4.7.2**, pour Visual Studio 2019 et 2022
- 🟣 **VB.NET, .NET 10**, pour Visual Studio 2026 (recommandé) ou 2022, et le SDK .NET 10
- 🟢 **C#, .NET 10**, pour Visual Studio 2026 (recommandé) ou 2022, et le SDK .NET 10
- 🟠 **Free Pascal, Lazarus**, un programme natif qui n'a besoin d'aucun runtime

Les quatre éditions ont la même fenêtre, les mêmes critères et un moteur de recherche
conçu de la même façon, et elles donnent les mêmes résultats. Chacune est accompagnée du
script de son installeur.

**FindFile est propre à Windows** : il s'appuie sur l'API de Windows et ne fonctionne
pas sur les autres systèmes.

> L'interface du programme, les commentaires du code et la documentation détaillée
> (dossier `docs`) sont en anglais.

---

## ✨ Fonctionnalités

- 🔤 Recherche par **nom** avec des jokers, dans un ou plusieurs dossiers, avec ou sans les sous-dossiers
- 📄 Recherche par **contenu** : fichiers ANSI, UTF-8 et UTF-16 ; respect de la casse, mot entier, texte exclu
- 📅 Critères sur les **dates** (création, modification, accès), la **taille** et les **attributs** des fichiers
- 🚦 **Filtres d'inclusion et d'exclusion** sur le chemin complet
- 🧵 Recherche dans un **thread d'arrière-plan** ou dans le thread de la fenêtre
- 📊 Résultats **triables** par nom, emplacement, taille et date, avec les icônes système des fichiers
- 💾 **Export** des résultats en CSV ou dans le presse-papiers
- 🧱 Un **composant de recherche réutilisable** (classe `FindFile` en VB.NET et en C#, `TFindFile` en Pascal)

---

## 🧩 Les quatre éditions

| | 🟣 VB.NET, .NET Framework 4.7.2 | 🟣 VB.NET, .NET 10 | 🟢 C#, .NET 10 | 🟠 Free Pascal / Lazarus |
| --- | --- | --- | --- | --- |
| **Dossier** | [`src/vbnet-net472`](src/vbnet-net472) | [`src/vbnet-net10`](src/vbnet-net10) | [`src/csharp-net10`](src/csharp-net10) | [`src/lazarus-fpc`](src/lazarus-fpc) |
| **Langage** | VB.NET, Windows Forms | VB.NET, Windows Forms | C#, Windows Forms | Pascal Objet, LCL |
| **Se compile avec** | Visual Studio 2019 ou 2022 | Visual Studio 2026 (recommandé) ou le SDK .NET 10 seul ; Visual Studio 2022 [à deux conditions](docs/EDITIONS.md#-visual-studio-2022-and-net-10) | Visual Studio 2026 (recommandé) ou le SDK .NET 10 seul ; Visual Studio 2022 [à deux conditions](docs/EDITIONS.md#-visual-studio-2022-and-net-10) | Lazarus 4.8 (Free Pascal 3.2.2) |
| **Nécessaire pour l'exécuter** | .NET Framework 4.7.2 ou supérieur : inclus dans Windows 10 (1803 et suivants) et Windows 11 | .NET 10 Desktop Runtime (x64) | .NET 10 Desktop Runtime (x64) | Rien : un seul exécutable natif 64 bits |
| **Installeur** | `FindFile-1.0-setup.exe` | `FindFile-1.0-net10-setup.exe`, qui propose de télécharger le runtime s'il est absent | `FindFile-1.0-csharp-setup.exe`, qui propose de télécharger le runtime s'il est absent | `FindFile-1.0-lazarus-setup.exe` |
| **En savoir plus** | [README](src/vbnet-net472/README.md) | [README](src/vbnet-net10/README.md) | [README](src/csharp-net10/README.md) | [README](src/lazarus-fpc/README.md) |

Les différences entre les éditions sont décrites dans [docs/EDITIONS.md](docs/EDITIONS.md).

---

## 🚀 Démarrage rapide

### Prérequis

- Windows (64 bits)
- L'outil de l'édition que vous voulez compiler : voir le tableau ci-dessus
- [Inno Setup](https://www.innosetup.com) 6.3 ou supérieur, uniquement pour construire un installeur

### Récupérer les sources

```bat
git clone https://github.com/NDXDeveloper/FindFile.git
cd FindFile
```

### Compiler et lancer une édition

**VB.NET, .NET Framework 4.7.2** : ouvrez `src\vbnet-net472\FindFile.sln` dans Visual
Studio 2019 ou 2022, puis compilez et lancez (F5).

**VB.NET, .NET 10** : ouvrez `src\vbnet-net10\FindFile.sln` dans Visual Studio 2026, qui
est recommandé, ou utilisez le SDK .NET 10 :

```bat
dotnet build src\vbnet-net10\FindFile.sln -c Release
```

**C#, .NET 10** : ouvrez `src\csharp-net10\FindFile.sln` dans Visual Studio 2026, qui
est recommandé, ou utilisez le SDK .NET 10 :

```bat
dotnet build src\csharp-net10\FindFile.sln -c Release
```

Visual Studio 2022 peut aussi compiler les deux éditions .NET 10, à condition de disposer
du SDK .NET 10.0.1xx : la marche à suivre est dans
[docs/EDITIONS.md](docs/EDITIONS.md#-visual-studio-2022-and-net-10) (en anglais).

**Free Pascal / Lazarus** : ouvrez `src\lazarus-fpc\FindFileApp.lpi` dans Lazarus et
choisissez Exécuter > Construire, ou utilisez `lazbuild` :

```bat
cd src\lazarus-fpc
lazbuild FindFileApp.lpi
```

### Utiliser le programme

Saisissez un nom de fichier avec des jokers, un dossier, puis cliquez sur **Find**. Les
autres pages de la fenêtre ajoutent des critères sur les dates, la taille, les attributs
et les chemins. Le guide complet est dans [docs/USAGE.md](docs/USAGE.md) (en anglais).

---

## 📁 Structure du projet

```
FindFile/
├── README.md                  # Présentation (anglais)
├── README.fr.md               # Ce fichier
├── TOC.md                     # Table des matières du dépôt
├── CHANGELOG.md               # Historique des versions
├── LICENSE                    # Licence MIT
├── docs/
│   ├── USAGE.md               # Utiliser le programme
│   ├── COMPONENT.md           # Utiliser le moteur de recherche dans votre projet
│   ├── EDITIONS.md            # Les quatre éditions : différences, compilation, installeurs
│   └── images/                # Captures d'écran
└── src/
    ├── vbnet-net472/          # Édition VB.NET pour le .NET Framework 4.7.2
    │   ├── FindFile.sln
    │   ├── FindFile/          # Projet : fenêtre principale, et le composant dans FindFile/FindFile/
    │   └── setup/             # Script Inno Setup et commande de construction
    ├── vbnet-net10/           # Édition VB.NET pour .NET 10
    │   ├── FindFile.sln
    │   ├── FindFile/
    │   └── setup/
    ├── csharp-net10/          # Édition C# pour .NET 10
    │   ├── FindFile.sln
    │   ├── FindFile/
    │   └── setup/
    └── lazarus-fpc/           # Édition Free Pascal
        ├── FindFileApp.lpi    # Projet Lazarus
        ├── Main.pas, Main.lfm # Fenêtre principale
        ├── findfile/          # Le composant : FindFile.pas
        └── setup/
```

Chaque dossier de `src` est complet à lui seul : il a son README, sa copie de la licence
et son `.gitignore`, et il se compile sans les autres.

---

## 🔧 Utiliser le moteur de recherche dans votre projet

Le moteur de recherche ne dépend pas de la fenêtre du programme. En VB.NET et en C#,
c'est la classe `FindFile` (dossier `FindFile\FindFile` des trois éditions .NET) ; en
Free Pascal, c'est le composant `TFindFile` (unité `findfile\FindFile.pas`).

```vb
Using finder As New FindFile()
    finder.Criteria.Files.Location = "C:\Projects"
    finder.Criteria.Files.FileName = "*.vb;*.cs"
    finder.Criteria.Content.Phrase = "TODO"
    AddHandler finder.FileMatch,
        Sub(sender, e) Console.WriteLine(e.FileInfo.Location & e.FileInfo.Name)
    finder.Execute()    ' rend la main à la fin de la recherche, sauf si Threaded vaut True
End Using
```

```csharp
using (var finder = new FindFile())
{
    finder.Criteria.Files.Location = @"C:\Projects";
    finder.Criteria.Files.FileName = "*.vb;*.cs";
    finder.Criteria.Content.Phrase = "TODO";
    finder.FileMatch += (sender, e) => Console.WriteLine(e.FileInfo.Location + e.FileInfo.Name);
    finder.Execute();    // rend la main à la fin de la recherche, sauf si Threaded vaut true
}
```

```pascal
Finder := TFindFile.Create(nil);
try
  Finder.Criteria.Files.Location := 'C:\Projects';
  Finder.Criteria.Files.FileName := '*.pas;*.lpr';
  Finder.Criteria.Content.Phrase := 'TODO';
  Finder.OnFileMatch := @FileMatch;
  Finder.Execute;    // rend la main à la fin de la recherche, sauf si Threaded vaut True
finally
  Finder.Free;
end;
```

Les critères, les événements, les threads et la syntaxe des masques sont expliqués dans
[docs/COMPONENT.md](docs/COMPONENT.md) (en anglais).

---

## 📦 Installeurs

Chaque édition a un dossier `setup` contenant un script
[Inno Setup](https://www.innosetup.com) (`FindFile.iss`) et une commande qui compile le
programme, puis son installeur :

```bat
src\vbnet-net472\setup\build.cmd
src\vbnet-net10\setup\build.cmd
src\csharp-net10\setup\build.cmd
src\lazarus-fpc\setup\build.cmd
```

L'installeur est écrit dans le dossier `setup\Output` de l'édition. Les quatre installeurs
fonctionnent de la même façon : français ou anglais, installation pour l'utilisateur
courant ou pour tous les utilisateurs, icône sur le bureau en option, copie du code
source en option.

Ils installent **le même produit** : installer une édition remplace l'édition déjà
installée. Plus de détails dans [docs/EDITIONS.md](docs/EDITIONS.md#-installers).

---

## 📚 Documentation

- 📑 [TOC.md](TOC.md) : table des matières du dépôt
- 📘 [docs/USAGE.md](docs/USAGE.md) : utiliser le programme, page par page
- 🧱 [docs/COMPONENT.md](docs/COMPONENT.md) : utiliser le moteur de recherche dans votre projet
- 🧩 [docs/EDITIONS.md](docs/EDITIONS.md) : les quatre éditions, leur compilation et leurs installeurs
- 🕘 [CHANGELOG.md](CHANGELOG.md) : historique des versions
- 📄 Le README de chaque édition : [VB.NET, .NET Framework 4.7.2](src/vbnet-net472/README.md), [VB.NET, .NET 10](src/vbnet-net10/README.md), [C#, .NET 10](src/csharp-net10/README.md), [Free Pascal / Lazarus](src/lazarus-fpc/README.md)

---

## ❓ FAQ

**Quelle édition choisir ?**  
Pour utiliser le programme, n'importe laquelle : elles font la même chose. L'édition
Lazarus n'a besoin de rien d'autre sur l'ordinateur ; l'édition .NET Framework fonctionne
telle quelle sous Windows 10 et 11 ; les deux éditions .NET 10 ont besoin du .NET 10
Desktop Runtime. Pour réutiliser le moteur de recherche, prenez l'édition écrite dans le langage
de votre projet.

**Puis-je utiliser Visual Studio 2022 pour les éditions .NET 10 ?**  
Oui, mais Visual Studio 2026 est recommandé : c'est la version dans laquelle Microsoft
prend en charge .NET 10. Visual Studio 2022 doit être en version 17.14 et a besoin du SDK
.NET 10.0.1xx, pas d'un SDK plus récent ; il compile alors les projets avec un
avertissement. La marche à suivre est dans
[docs/EDITIONS.md](docs/EDITIONS.md#-visual-studio-2022-and-net-10) (en anglais).

**Pourquoi FindFile ne fonctionne-t-il que sous Windows ?**  
Le moteur de recherche lit les dossiers avec `FindFirstFile` et `FindNextFile`, et la
fenêtre demande les icônes des fichiers au shell de Windows. C'est vrai aussi pour
l'édition Lazarus, bien que Lazarus existe pour d'autres systèmes.

**Pourquoi les fichiers cachés et les fichiers système ne sont-ils pas trouvés ?**  
Par défaut, la recherche ignore les fichiers et les dossiers qui ont l'attribut Caché ou
Système, comme le composant d'origine. Dans la page **Size & Attributes**, mettez ces
deux cases dans l'état « ignoré » pour les rechercher aussi.

**Puis-je utiliser le moteur de recherche dans un programme commercial ?**  
Oui. La licence MIT le permet : conservez la mention de copyright et le texte de la
licence avec les fichiers source que vous réutilisez.

**Où est le programme prêt à installer ?**  
Ce dépôt contient les sources. Compilez le programme ou son installeur comme expliqué
ci-dessus.

---

## 📝 Licence

FindFile est publié sous **licence MIT** : voir [LICENSE](LICENSE).

Copyright (c) 2026 NdxDev

Chaque édition garde une copie de la licence (`LICENSE.txt`) dans son dossier, parce que
son installeur la livre avec le programme.

---

## 👤 Auteur

**NdxDev**

- 📧 Email : [ndxdev@gmail.com](mailto:ndxdev@gmail.com)
- 🐙 GitHub : [NDXDeveloper](https://github.com/NDXDeveloper)

---

## 🙏 Remerciements

FindFile n'existerait pas sans **TFindFile**, le composant Delphi écrit par
Kambiz R. Khojasteh : le moteur de recherche, ses critères et la disposition de la
fenêtre principale en sont le portage. Un grand merci à lui pour son travail, et pour
avoir aimablement donné son accord (décembre 2026) à la publication de ce portage sous
licence MIT.

---

<div align="center">

**🔎 Bonnes recherches avec FindFile ! 🚀**

[![GitHub stars](https://img.shields.io/github/stars/NDXDeveloper/FindFile?style=social)](https://github.com/NDXDeveloper/FindFile)
[![GitHub followers](https://img.shields.io/github/followers/NDXDeveloper?style=social)](https://github.com/NDXDeveloper)

**[⬆ Retour en haut](#-findfile)**

*Dernière mise à jour : décembre 2026*  
*Version de FindFile : 1.0*

</div>
