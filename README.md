# 📇 Annuaire d'entreprise

Application de bureau Windows pour consulter et gérer l'annuaire des salariés d'une entreprise multi-sites.
Elle permet de rechercher un collaborateur par nom, service ou site, d'exporter sa fiche en PDF, et propose un espace administrateur pour gérer les salariés, les services et les sites.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![WPF](https://img.shields.io/badge/UI-WPF-0C54C2)
![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white)
![Plateforme](https://img.shields.io/badge/plateforme-Windows-0078D6?logo=windows&logoColor=white)

---

## Sommaire

- [Fonctionnalités](#-fonctionnalités)
- [Captures d'écran](#-captures-décran)
- [Technologies](#-technologies)
- [Architecture](#-architecture)
- [Prérequis](#-prérequis)
- [Installation et lancement](#-installation-et-lancement)
- [Utilisation](#-utilisation)
- [Structure du projet](#-structure-du-projet)
- [Modèle de données](#-modèle-de-données)
- [Pistes d'amélioration](#-pistes-damélioration)
- [Auteur](#-auteur)

---

## ✨ Fonctionnalités

### Consultation (tous les utilisateurs)
- 🔍 **Recherche instantanée** par nom, prénom, e-mail, fonction, service, site ou ville
- 🎯 **Filtres avancés** par site et par service, combinables avec la recherche
- 👤 **Fiche détaillée** d'un salarié
- 📄 **Export PDF** de la fiche d'un salarié

### Administration (accès protégé par mot de passe)
- ➕ Ajout, modification et suppression de **salariés** (suppression multiple possible)
- 🏢 Gestion des **services** et des **sites**
- 🌐 **Import de salariés de test** depuis l'API publique [RandomUser](https://randomuser.me)
- 💾 Enregistrement des modifications en base de données

### Technique
- 🗄️ Base **SQLite** créée et alimentée automatiquement au premier lancement
- 📝 **Journalisation** des actions (recherches, connexions, ajouts, suppressions, exports) dans un fichier de log

---

## 📸 Captures d'écran

![Recherche](docs/screenshots/main-view.png)

![Administration](docs/screenshots/admin.png)

---

## 🛠 Technologies

| Domaine | Technologie |
|---|---|
| Langage | C# 14 / .NET 10 |
| Interface | WPF (XAML) |
| Architecture | MVVM, Repository |
| Accès aux données | Entity Framework Core 10 |
| Base de données | SQLite |
| API externe | RandomUser.me (HttpClient, System.Text.Json) |
| Export | Génération de PDF sans librairie externe |

---

## 🏗 Architecture

L'application suit le patron **MVVM** (Model – View – ViewModel), complété par une couche **Repository** pour isoler l'accès aux données.

```
┌──────────────┐    Binding     ┌──────────────────┐            ┌────────────────┐
│    Views     │ ─────────────► │    ViewModels    │ ─────────► │  Repositories  │
│   (XAML)     │ ◄───────────── │ (logique d'écran)│            │ (accès données)│
└──────────────┘  Notifications └──────────────────┘            └───────┬────────┘
                                         │                              │
                                         ▼                              ▼
                                 ┌──────────────┐               ┌──────────────┐
                                 │   Services   │               │  AppDbContext│
                                 │ Auth, API,   │               │  (EF Core)   │
                                 │ PDF, Logs    │               │   SQLite     │
                                 └──────────────┘               └──────────────┘
```

- **Models** : les entités métier (`Salarie`, `Service`, `Site`)
- **Views** : les écrans en XAML, sans logique métier
- **ViewModels** : la logique de présentation, exposée via des propriétés et des commandes (`ICommand` / `RelayCommand`)
- **Repositories** : les opérations de lecture et d'écriture sur la base
- **Services** : les fonctions transverses (authentification, appel d'API, export PDF, logs)

---

## ✅ Prérequis

- **Windows** 10 ou 11 (WPF ne fonctionne que sous Windows)
- [**SDK .NET 10**](https://dotnet.microsoft.com/download/dotnet/10.0)
- *(Optionnel)* Visual Studio ou JetBrains Rider compatible .NET 10

---

## 🚀 Installation et lancement

```bash
# 1. Cloner le dépôt
git clone https://github.com/ALT-abr/annuaire.git
cd annuaire

# 2. Restaurer les dépendances
dotnet restore

# 3. Lancer l'application
dotnet run
```

Avec Visual Studio, il suffit d'ouvrir `appWPF.sln` et d'appuyer sur **F5**.

Au premier lancement, la base `Data/annuaire.db` est créée automatiquement à côté de l'exécutable, avec des données d'exemple (3 services, 2 sites, 3 salariés).

---

## 📖 Utilisation

1. **Rechercher un salarié** : tapez dans la barre de recherche, les résultats se mettent à jour en direct.
2. **Filtrer** : choisissez un site et/ou un service dans les listes déroulantes.
3. **Exporter une fiche** : sélectionnez un salarié puis cliquez sur *Exporter en PDF*.
4. **Administrer** : ouvrez l'onglet d'administration et connectez-vous.

> 🔑 **Mot de passe administrateur par défaut :** `admin`
> Ce mot de passe est prévu pour la démonstration uniquement (voir [Pistes d'amélioration](#-pistes-damélioration)).

Les journaux d'activité sont écrits dans `Logs/application.log`, à côté de l'exécutable.

---

## 📁 Structure du projet

```
annuaire/
├── Data/
│   ├── AppDbContext.cs          # Contexte EF Core et configuration SQLite
│   └── DbSeeder.cs              # Création de la base et données d'exemple
├── Models/
│   ├── Salarie.cs
│   ├── Service.cs
│   └── Site.cs
├── Repositories/                # Accès aux données par entité
│   ├── SalarieRepository.cs
│   ├── ServiceRepository.cs
│   └── SiteRepository.cs
├── Services/
│   ├── ApiService.cs            # Appel de l'API RandomUser
│   ├── AuthService.cs           # Authentification administrateur
│   ├── LogService.cs            # Journalisation dans un fichier
│   └── PdfService.cs            # Génération de la fiche PDF
├── ViewModels/
│   ├── MainViewModel.cs         # Point d'entrée, assemble les dépendances
│   ├── SearchViewModel.cs       # Recherche, filtres, export
│   ├── AdminViewModel.cs        # Gestion des données
│   └── RelayCommand.cs          # Implémentation de ICommand
├── Views/
│   ├── SearchView.xaml
│   ├── AdminView.xaml
│   └── EmployeeDetailView.xaml
├── App.xaml
├── MainWindow.xaml
├── appWPF.csproj
└── appWPF.sln
```

---

## 🗃 Modèle de données

```
┌──────────────┐         ┌──────────────────┐         ┌──────────────┐
│   Service    │ 0..1  * │     Salarie      │ *  0..1 │     Site     │
├──────────────┤◄────────┤──────────────────├────────►├──────────────┤
│ Id           │         │ Id               │         │ Id           │
│ Nom          │         │ Nom, Prenom      │         │ Nom          │
└──────────────┘         │ Email, Telephone │         │ Ville        │
                         │ Fonction         │         └──────────────┘
                         └──────────────────┘
```

Un salarié appartient à un service et à un site. Si un service ou un site est supprimé, les salariés concernés sont conservés et le lien est simplement retiré (`ON DELETE SET NULL`).

---

## 🔭 Pistes d'amélioration

- [ ] Stocker le mot de passe administrateur sous forme de **hash** (BCrypt) au lieu de le garder en dur dans le code
- [ ] Ajouter la **validation des saisies** (format de l'e-mail, du téléphone, champs obligatoires)
- [ ] Mettre en place l'**injection de dépendances** (`Microsoft.Extensions.DependencyInjection`)
- [ ] Ajouter des **tests unitaires** sur les ViewModels et les Repositories (xUnit)
- [ ] Utiliser les **migrations EF Core** à la place de `EnsureCreated()`
- [ ] Ajouter un **import / export CSV** de l'annuaire

---

## 👤 Auteur

**Abderahmane ALIOUAT**
Étudiant développeur informatique au CESI

[![GitHub](https://img.shields.io/badge/GitHub-ALT--abr-181717?logo=github)](https://github.com/ALT-abr)
[![Portfolio](https://img.shields.io/badge/Portfolio-alt--abr.github.io-0A66C2?logo=googlechrome&logoColor=white)](https://alt-abr.github.io/portfolio/)
---

*Projet réalisé dans un cadre de formation et de perfectionnement en développement d'applications desktop .NET.*
