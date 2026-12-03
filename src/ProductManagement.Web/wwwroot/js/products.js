const deleteModal = document.getElementById("delete-modal");

deleteModal.addEventListener("show.bs.modal", (event) => {
    const button = event.relatedTarget;
    document.getElementById("delete-form").action = button.dataset.deleteUrl;
    document.getElementById("delete-product-name").textContent = button.dataset.productName;
});
