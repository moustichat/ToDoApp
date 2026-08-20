using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoApp.Migrations
{
    /// <inheritdoc />
    public partial class AddDemoTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "DueDate", "Priority", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 8, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "Rassembler les points de discussion et le planning de la semaine.", new DateTime(2026, 8, 21, 0, 0, 0, 0, DateTimeKind.Local), 2, 0, "Préparer la réunion du lundi" },
                    { 2, 1, new DateTime(2026, 8, 16, 10, 30, 0, 0, DateTimeKind.Unspecified), "Confirmer la date de livraison et envoyer le devis final.", new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Local), 1, 1, "Rappeler le client" },
                    { 3, 3, new DateTime(2026, 8, 17, 13, 15, 0, 0, DateTimeKind.Unspecified), "Valider le correctif sur le formulaire de création et vérifier le commit de test.", new DateTime(2026, 8, 18, 0, 0, 0, 0, DateTimeKind.Local), 3, 2, "Finaliser la correction du bug" },
                    { 4, 1, new DateTime(2026, 8, 18, 8, 45, 0, 0, DateTimeKind.Unspecified), "Vérifier les tâches de la semaine et classer les priorités.", new DateTime(2026, 8, 23, 0, 0, 0, 0, DateTimeKind.Local), 0, 0, "Mettre à jour la checklist" },
                    { 5, 2, new DateTime(2026, 8, 18, 15, 0, 0, 0, DateTimeKind.Unspecified), "Identifier les tâches à faire et répartir les charges par personne.", new DateTime(2026, 8, 22, 0, 0, 0, 0, DateTimeKind.Local), 2, 1, "Préparer le sprint suivant" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Tasks",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
