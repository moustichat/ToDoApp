// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.querySelectorAll(".status-form").forEach((form) => {
	form.addEventListener("submit", async (event) => {
		event.preventDefault();

		const response = await fetch(form.action, {
			method: "POST",
			headers: { "X-Requested-With": "XMLHttpRequest" },
			body: new FormData(form)
		});

		if (!response.ok) {
			window.location.reload();
			return;
		}

		const result = await response.json();
		const row = form.closest("tr");
		const statusBadge = row.querySelector(".task-status");
		if (statusBadge) {
			statusBadge.textContent = result.status;
			statusBadge.className = "task-status badge " + ({
				Todo: "bg-secondary",
				InProgress: "bg-info",
				Done: "bg-success"
			}[result.status] || "bg-secondary");
		}

		const nextStatus = form.querySelector("input[name='newStatus']");
		const statusButton = form.querySelector(".status-button");
		const archiveForm = row.querySelector(".archive-form");
		if (result.status === "Done" && !archiveForm) {
			const newArchiveForm = document.createElement("form");
			newArchiveForm.action = "/Tasks/Archive";
			newArchiveForm.method = "post";
			newArchiveForm.className = "d-inline archive-form";
			newArchiveForm.innerHTML = `<input type="hidden" name="id" value="${form.querySelector("input[name='id']").value}">
				<input type="hidden" name="__RequestVerificationToken" value="${form.querySelector("input[name='__RequestVerificationToken']").value}">
				<button type="submit" class="btn btn-sm btn-outline-dark">Archiver</button>`;
			form.parentElement.appendChild(newArchiveForm);
		} else if (result.status !== "Done" && archiveForm) {
			archiveForm.remove();
		}

		if (result.status === "Todo") {
			nextStatus.value = "InProgress";
			statusButton.textContent = "Démarrer";
			statusButton.className = "btn btn-sm btn-outline-success status-button";
		} else if (result.status === "InProgress") {
			nextStatus.value = "Done";
			statusButton.textContent = "Terminer";
			statusButton.className = "btn btn-sm btn-outline-success status-button";
		} else {
			nextStatus.value = "Todo";
			statusButton.textContent = "Réouvrir";
			statusButton.className = "btn btn-sm btn-outline-warning status-button";
		}
	});
});
