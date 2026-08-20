using Microsoft.EntityFrameworkCore;
using TodoApp.Models;
using TaskStatusModel = TodoApp.Models.TaskStatus;

namespace TodoApp.Data;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {
    }

    public DbSet<TodoTask> Tasks { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TodoTask>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Tasks)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Personnel", Color = "#FF6B6B" },
            new Category { Id = 2, Name = "Travail", Color = "#4ECDC4" }
        );

        modelBuilder.Entity<TodoTask>().HasData(
            new TodoTask { Id = 1, Title = "Préparer la réunion du lundi", Description = "Rassembler les points de discussion et le planning de la semaine.", Priority = Priority.High, Status = TaskStatusModel.Todo, DueDate = DateTime.Today.AddDays(2), CreatedAt = new DateTime(2026, 8, 15, 9, 0, 0), CategoryId = 2, IsArchived = false },
            new TodoTask { Id = 2, Title = "Rappeler le client", Description = "Confirmer la date de livraison et envoyer le devis final.", Priority = Priority.Medium, Status = TaskStatusModel.InProgress, DueDate = DateTime.Today.AddDays(1), CreatedAt = new DateTime(2026, 8, 16, 10, 30, 0), CategoryId = 1 },
            new TodoTask { Id = 3, Title = "Finaliser la correction du bug", Description = "Valider le correctif sur le formulaire de création et vérifier le commit de test.", Priority = Priority.Critical, Status = TaskStatusModel.Done, DueDate = DateTime.Today.AddDays(-1), CreatedAt = new DateTime(2026, 8, 17, 13, 15, 0), CategoryId = 2 },
            new TodoTask { Id = 4, Title = "Mettre à jour la checklist", Description = "Vérifier les tâches de la semaine et classer les priorités.", Priority = Priority.Low, Status = TaskStatusModel.Todo, DueDate = DateTime.Today.AddDays(4), CreatedAt = new DateTime(2026, 8, 18, 8, 45, 0), CategoryId = 1 },
            new TodoTask { Id = 5, Title = "Préparer le sprint suivant", Description = "Identifier les tâches à faire et répartir les charges par personne.", Priority = Priority.High, Status = TaskStatusModel.InProgress, DueDate = DateTime.Today.AddDays(3), CreatedAt = new DateTime(2026, 8, 18, 15, 0, 0), CategoryId = 2 },
            new TodoTask { Id = 6, Title = "Valider la page d'accueil", Description = "Vérifier le rendu visuel et le message d'accueil avant le déploiement interne.", Priority = Priority.Medium, Status = TaskStatusModel.Todo, DueDate = DateTime.Today.AddDays(5), CreatedAt = new DateTime(2026, 8, 19, 9, 15, 0), CategoryId = 2 },
            new TodoTask { Id = 7, Title = "Créer le compte-rendu de sprint", Description = "Synthétiser les progrès et les blocages de la sprint review.", Priority = Priority.High, Status = TaskStatusModel.InProgress, DueDate = DateTime.Today.AddDays(-2), CreatedAt = new DateTime(2026, 8, 19, 11, 0, 0), CategoryId = 2 },
            new TodoTask { Id = 8, Title = "Relire les consignes du TP", Description = "Vérifier les éléments bonus et la cohérence avec l'énoncé fourni.", Priority = Priority.Low, Status = TaskStatusModel.Done, DueDate = DateTime.Today.AddDays(-3), CreatedAt = new DateTime(2026, 8, 14, 14, 20, 0), CategoryId = 2 },
            new TodoTask { Id = 9, Title = "Vérifier l'intégration du formulaire", Description = "Contrôler les champs obligatoires et les messages d'erreur côté client.", Priority = Priority.Critical, Status = TaskStatusModel.InProgress, DueDate = DateTime.Today.AddDays(1), CreatedAt = new DateTime(2026, 8, 18, 16, 45, 0), CategoryId = 2 },
            new TodoTask { Id = 10, Title = "Préparer la note de synthèse", Description = "Rédiger les principaux constats du projet et les améliorations à faire.", Priority = Priority.Medium, Status = TaskStatusModel.Todo, DueDate = DateTime.Today.AddDays(4), CreatedAt = new DateTime(2026, 8, 17, 8, 0, 0), CategoryId = 1 },
            new TodoTask { Id = 11, Title = "Contrôler les permissions d'accès", Description = "S'assurer que les utilisateurs voient uniquement les tâches autorisées.", Priority = Priority.High, Status = TaskStatusModel.Todo, DueDate = DateTime.Today.AddDays(6), CreatedAt = new DateTime(2026, 8, 16, 15, 35, 0), CategoryId = 1 },
            new TodoTask { Id = 12, Title = "Tester la suppression de tâche", Description = "Vérifier le message de confirmation et la redirection après suppression.", Priority = Priority.Low, Status = TaskStatusModel.Done, DueDate = DateTime.Today.AddDays(-4), CreatedAt = new DateTime(2026, 8, 15, 18, 10, 0), CategoryId = 2 },
            new TodoTask { Id = 13, Title = "Nettoyer le code du contrôleur", Description = "Réduire la duplication et organiser les méthodes de filtrage pour plus de clarté.", Priority = Priority.Medium, Status = TaskStatusModel.InProgress, DueDate = DateTime.Today.AddDays(2), CreatedAt = new DateTime(2026, 8, 18, 10, 10, 0), CategoryId = 2 },
            new TodoTask { Id = 14, Title = "Préparer les captures d'écran", Description = "Récupérer les écrans de l'application pour le livrable final.", Priority = Priority.High, Status = TaskStatusModel.Todo, DueDate = DateTime.Today.AddDays(7), CreatedAt = new DateTime(2026, 8, 19, 13, 50, 0), CategoryId = 2 },
            new TodoTask { Id = 15, Title = "Valider le dashboard final", Description = "Contrôler les nombres, filtres et liens entre dashboard et liste des tâches.", Priority = Priority.Critical, Status = TaskStatusModel.InProgress, DueDate = DateTime.Today.AddDays(0), CreatedAt = new DateTime(2026, 8, 19, 14, 30, 0), CategoryId = 2 }
        );
    }
}
