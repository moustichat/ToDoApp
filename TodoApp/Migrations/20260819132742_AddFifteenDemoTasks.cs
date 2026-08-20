using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoApp.Migrations
{
    /// <inheritdoc />
    public partial class AddFifteenDemoTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "DueDate", "Priority", "Status", "Title" },
                values: new object[,]
                {
                    { 6, 2, new DateTime(2026, 8, 19, 9, 15, 0, 0, DateTimeKind.Unspecified), "Vérifier le rendu visuel et le message d'accueil avant le déploiement interne.", new DateTime(2026, 8, 24, 0, 0, 0, 0, DateTimeKind.Local), 1, 0, "Valider la page d'accueil" },
                    { 7, 2, new DateTime(2026, 8, 19, 11, 0, 0, 0, DateTimeKind.Unspecified), "Synthétiser les progrès et les blocages de la sprint review.", new DateTime(2026, 8, 17, 0, 0, 0, 0, DateTimeKind.Local), 2, 1, "Créer le compte-rendu de sprint" },
                    { 8, 2, new DateTime(2026, 8, 14, 14, 20, 0, 0, DateTimeKind.Unspecified), "Vérifier les éléments bonus et la cohérence avec l'énoncé fourni.", new DateTime(2026, 8, 16, 0, 0, 0, 0, DateTimeKind.Local), 0, 2, "Relire les consignes du TP" },
                    { 9, 3, new DateTime(2026, 8, 18, 16, 45, 0, 0, DateTimeKind.Unspecified), "Contrôler les champs obligatoires et les messages d'erreur côté client.", new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Local), 3, 1, "Vérifier l'intégration du formulaire" },
                    { 10, 1, new DateTime(2026, 8, 17, 8, 0, 0, 0, DateTimeKind.Unspecified), "Rédiger les principaux constats du projet et les améliorations à faire.", new DateTime(2026, 8, 23, 0, 0, 0, 0, DateTimeKind.Local), 1, 0, "Préparer la note de synthèse" },
                    { 11, 1, new DateTime(2026, 8, 16, 15, 35, 0, 0, DateTimeKind.Unspecified), "S'assurer que les utilisateurs voient uniquement les tâches autorisées.", new DateTime(2026, 8, 25, 0, 0, 0, 0, DateTimeKind.Local), 2, 0, "Contrôler les permissions d'accès" },
                    { 12, 2, new DateTime(2026, 8, 15, 18, 10, 0, 0, DateTimeKind.Unspecified), "Vérifier le message de confirmation et la redirection après suppression.", new DateTime(2026, 8, 15, 0, 0, 0, 0, DateTimeKind.Local), 0, 2, "Tester la suppression de tâche" },
                    { 13, 2, new DateTime(2026, 8, 18, 10, 10, 0, 0, DateTimeKind.Unspecified), "Réduire la duplication et organiser les méthodes de filtrage pour plus de clarté.", new DateTime(2026, 8, 21, 0, 0, 0, 0, DateTimeKind.Local), 1, 1, "Nettoyer le code du contrôleur" },
                    { 14, 3, new DateTime(2026, 8, 19, 13, 50, 0, 0, DateTimeKind.Unspecified), "Récupérer les écrans de l'application pour le livrable final.", new DateTime(2026, 8, 26, 0, 0, 0, 0, DateTimeKind.Local), 2, 0, "Préparer les captures d'écran" },
                    { 15, 3, new DateTime(2026, 8, 19, 14, 30, 0, 0, DateTimeKind.Unspecified), "Contrôler les nombres, filtres et liens entre dashboard et liste des tâches.", new DateTime(2026, 8, 19, 0, 0, 0, 0, DateTimeKind.Local), 3, 1, "Valider le dashboard final" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}
