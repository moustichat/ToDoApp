# TP3 - CRUD complet (Create, Read, Update, Delete)

## Objectifs

Créer une application complète de gestion de tâches (Todo List) avec toutes les opérations CRUD.

## Contexte

Application de gestion de tâches avec:
- **Tasks** (tâches): titre, description, priorité, statut, date échéance
- **Categories** (catégories): nom, couleur
- Relation: une tâche appartient à une catégorie

## Partie 1: Setup (15 min)

### Créer le projet

dotnet new mvc -n TodoApp
cd TodoApp
dotnet add package Microsoft.EntityFrameworkCore.SqlServer // Dans votre cas utilisez Design et Pomelo comme précédemment
dotnet add package Microsoft.EntityFrameworkCore.Tools


## Partie 2: Modèles (20 min)

### Models/Category.cs

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(50)]
    public string Name { get; set; }
    [StringLength(7)]  // #RRGGBB
    public string Color { get; set; }
    public List<TodoTask> Tasks { get; set; }
}


### Models/TodoTask.cs

public enum Priority { Low, Medium, High, Critical }
public enum TaskStatus { Todo, InProgress, Done }

public class TodoTask
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; }
    [StringLength(500)]
    public string Description { get; set; }
    public Priority Priority { get; set; }
    public TaskStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}


## Partie 3: DbContext et Migrations (15 min)

### Data/TodoDbContext.cs

- Créer DbContext avec DbSet<TodoTask> et DbSet<Category>
- Configurer relation avec Fluent API
- Seed 3 catégories: Personnel (#FF6B6B), Travail (#4ECDC4), Urgent (#FFE66D)

### Migrations

dotnet ef migrations add InitialCreate
dotnet ef database update


## Partie 4: Controller Tasks - Index (20 min)

### TasksController.Index()

- Récupérer toutes les tâches avec Include(Category)
- Filtrage optionnel: par statut, par catégorie, par priorité
- Tri: par date, par priorité
- Pagination: 10 tâches par page

### Views/Tasks/Index.cshtml

Tableau avec:
- Titre (lien vers Details)
- Catégorie (badge coloré)
- Priorité (icône)
- Statut (badge)
- Date échéance
- Actions (Edit, Delete, ChangeStatus)

## Partie 5: Create (25 min)

### GET /Tasks/Create

- Préparer ViewBag.Categories (SelectList)
- Préparer ViewBag.Priorities (enum → SelectList)
- Retourner vue

### POST /Tasks/Create

- Valider ModelState
- Ajouter CreatedAt = DateTime.Now
- SaveChanges
- TempData["Success"] = "Tâche créée"
- RedirectToAction Index

### View Create

Formulaire avec:
- Input text Title
- Textarea Description
- Select Category
- Select Priority
- Date picker DueDate
- Hidden Status = Todo par défaut

## Partie 6: Details (15 min)

### GET /Tasks/Details/{id}

- FindAsync avec Include(Category)
- Si null → NotFound
- Retourner vue

### View Details

Afficher:
- Toutes les informations
- Badge catégorie avec couleur
- Icône priorité
- Temps écoulé depuis création
- Boutons: Edit, Delete, Back to List

## Partie 7: Edit (25 min)

### GET /Tasks/Edit/{id}

- Charger tâche
- Préparer SelectList
- Retourner vue pré-remplie

### POST /Tasks/Edit

- Valider
- Update context
- SaveChanges
- TempData success
- Redirect Index

### View Edit

Formulaire identique à Create mais pré-rempli.

## Partie 8: Delete (15 min)

### GET /Tasks/Delete/{id}

- Charger avec Include
- Afficher confirmation

### POST /Tasks/DeleteConfirmed

- Remove
- SaveChanges
- Redirect Index

## Partie 9: Actions bonus (20 min)

### ChangeStatus

[HttpPost]
public async Task<IActionResult> ChangeStatus(int id, TaskStatus newStatus)
{
    var task = await _context.Tasks.FindAsync(id);
    if (task == null) return NotFound();

    task.Status = newStatus;
    await _context.SaveChangesAsync();

    return RedirectToAction("Index");
}


Ajouter boutons dans Index:
- "Démarrer" (Todo → InProgress)
- "Terminer" (InProgress → Done)
- "Réouvrir" (Done → Todo)

### MarkAsUrgent

Mettre Priority = Critical + envoyer notification

## Partie 10: Dashboard (25 min)

### GET /Home/Dashboard

Afficher statistiques:
- Nombre total de tâches
- Tâches par statut (graphique)
- Tâches par catégorie
- Tâches en retard (DueDate < Today && Status != Done)
- Tâches échéance proche (< 3 jours)

Utiliser ViewModels pour passer les données.

## Partie 11: Bonus

1. **Recherche**: ajouter barre de recherche (titre/description)
2. **Tri dynamique**: cliquer colonnes pour trier
3. **Validation côté client**: jQuery validation
4. **Modals**: Edit/Delete en modal Bootstrap
5. **AJAX**: ChangeStatus sans rechargement page
6. **Rappels**: tâches échéance aujourd'hui en rouge
7. **Archive**: déplacer tâches terminées vers archive

## Livrables

1. Code complet du projet (zip)
2. Captures d'écran: Index, Create, Edit, Dashboard
3. Export base de données (SQL script)

