# 📇 Annuaire d'Entreprises

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-13-239120?style=flat&logo=csharp&logoColor=white)
![WPF](https://img.shields.io/badge/UI-WPF-0078D4?style=flat&logo=windows&logoColor=white)
![EF Core](https://img.shields.io/badge/ORM-EF%20Core%2010-512BD4?style=flat)
![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?style=flat&logo=sqlite&logoColor=white)

Application desktop Windows développée en **C# / .NET 10** avec **WPF**, conçue pour centraliser, organiser et administrer un annuaire professionnel (entreprises, sites, services et collaborateurs). Le projet s'appuie sur le patron d'architecture **MVVM** et **Entity Framework Core** avec une base de données locale **SQLite**.

---

## 📋 Table des matières

- [Aperçu](#-aperçu)
- [Fonctionnalités](#-fonctionnalités)
- [Architecture & Stack technique](#-architecture--stack-technique)
- [Structure du projet](#-structure-du-projet)
- [Prérequis](#-prérequis)
- [Installation et lancement](#-installation-et-lancement)
- [Améliorations envisagées](#-améliorations-envisagées)
- [Auteur](#-auteur)

---

## 🖼️ Aperçu

> *Ajoutez ici une ou deux captures d'écran de l'interface principale (liste, recherche, fiche de détail ou formulaire d'édition).*

```markdown
![Interface principale](./docs/screenshots/main-view.png)
```

---

## ✨ Fonctionnalités

- **Gestion complète (CRUD)** : création, consultation, modification et suppression des fiches de l'annuaire.
- **Recherche et filtrage** : recherche rapide par nom, service, site ou coordonnées.
- **Persistance locale fiable** : stockage relationnel via **SQLite** et gestion du schéma par **Entity Framework Core**.
- **Interface réactive** : liaison de données (*Data Binding*) et séparation stricte entre l'interface graphique (XAML) et la logique métier.

---

## 🛠️ Architecture & Stack technique

### Technologies utilisées
- **Langage & Framework** : C# / .NET 10 (`net10.0-windows`)
- **Interface graphique** : WPF (Windows Presentation Foundation)
- **Accès aux données** : Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.Sqlite`)
- **Base de données** : SQLite (`Microsoft.Data.Sqlite`)
- **Injection de dépendances & Configuration** : `Microsoft.Extensions.DependencyInjection`, `Microsoft.Extensions.Logging`

### Choix d'architecture
Le projet applique le modèle **MVVM (Model-View-ViewModel)** afin de garantir :
- Une **séparation claire des responsabilités** (UI découplée de la logique applicative).
- Une **maintenabilité** et une **testabilité** accrues des règles métier.
- Une évolution facilitée vers d'autres fournisseurs de base de données grâce à EF Core.

---

## 📂 Structure du projet

```text
annuaire/
├── Data/                 # Contexte EF Core (DbContext) et configuration SQLite
├── Models/               # Entités métier (Entreprises, Collaborateurs, Services...)
├── ViewModels/           # Logique de présentation, commandes et états de vue
├── Views/                # Interfaces utilisateur WPF (.xaml / .xaml.cs)
├── Services/             # Services applicatifs et accès aux données
├── App.xaml              # Point d'entrée de l'application et ressources globales
└── Annuaire.csproj       # Configuration du projet et dépendances NuGet
```

*(Adaptez les noms de dossiers ci-dessus si votre arborescence interne diffère légèrement.)*

---

## ⚙️ Prérequis

- **Système d'exploitation** : Windows 10 ou Windows 11
- **SDK** : [.NET 10 SDK](https://dotnet.microsoft.com/download)
- **IDE recommandé** : Visual Studio 2022/2026 (avec la charge de travail *Développement Desktop .NET*) ou JetBrains Rider

---

## 🚀 Installation et lancement

1. **Cloner le dépôt**
   ```bash
   git clone https://github.com/ALT-abr/annuaire.git
   cd annuaire
   ```

2. **Restaurer les dépendances NuGet**
   ```bash
   dotnet restore
   ```

3. **Compiler le projet**
   ```bash
   dotnet build
   ```

4. **Lancer l'application**
   ```bash
   dotnet run
   ```
   > **Note** : La base de données SQLite est initialisée automatiquement au premier lancement (ou via `dotnet ef database update` si vous utilisez les migrations EF Core).

---

## 🗺️ Améliorations envisagées

- [ ] Exportation de l'annuaire au format CSV / PDF
- [ ] Ajout d'une suite de tests unitaires (xUnit / Moq) sur les ViewModels et Services
- [ ] Gestion des rôles (mode consultation vs mode administrateur)
- [ ] Mise en place d'un workflow CI GitHub Actions (`dotnet build` & `dotnet test`)

---

## 👤 Auteur

**ALT-abr**
- GitHub : [@ALT-abr](https://github.com/ALT-abr)

---

*Projet réalisé dans un cadre de formation et de perfectionnement en développement d'applications desktop .NET.*
