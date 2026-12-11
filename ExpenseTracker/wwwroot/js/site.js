(() => {
    "use strict";

    const modalElement = document.getElementById("confirmModal");
    const confirmButton = document.getElementById("confirmModalButton");
    const messageElement = document.getElementById("confirmModalMessage");
    let pendingForm = null;

    if (modalElement && confirmButton && messageElement) {
        const modal = bootstrap.Modal.getOrCreateInstance(modalElement);

        document.addEventListener("submit", event => {
            const form = event.target;
            if (!(form instanceof HTMLFormElement) || !form.dataset.confirm || form.dataset.confirmed === "true") {
                return;
            }

            event.preventDefault();
            pendingForm = form;
            messageElement.textContent = form.dataset.confirm;
            modal.show();
        });

        confirmButton.addEventListener("click", () => {
            if (!pendingForm) return;
            pendingForm.dataset.confirmed = "true";
            modal.hide();
            pendingForm.requestSubmit();
            pendingForm = null;
        });

        modalElement.addEventListener("hidden.bs.modal", () => {
            pendingForm = null;
        });
    }

    document.addEventListener("submit", event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || event.defaultPrevented) return;

        window.setTimeout(() => {
            form.querySelectorAll("button[type='submit']").forEach(button => {
                button.disabled = true;
                button.setAttribute("aria-busy", "true");
            });
        }, 0);
    });
})();
