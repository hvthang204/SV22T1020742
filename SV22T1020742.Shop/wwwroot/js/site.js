// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function paginationSearch(event, form, page) {
    if (event) event.preventDefault();
    if (!form) return false;

    const targetId = form.dataset.target;
    const targetEl = targetId ? document.getElementById(targetId) : null;
    if (!targetEl) return false;

    const pageInput = form.querySelector("input[name='Page']");
    if (pageInput) pageInput.value = page;

    const formData = new FormData(form);
    const query = new URLSearchParams(formData).toString();
    const fetchUrl = form.action + "?" + query;

    targetEl.innerHTML = `<div class="text-muted py-3">Đang tải dữ liệu...</div>`;

    fetch(fetchUrl, { method: "GET" })
        .then(res => res.text())
        .then(html => {
            targetEl.innerHTML = html;
        })
        .catch(() => {
            targetEl.innerHTML = `<div class="alert alert-danger">Không tải được dữ liệu.</div>`;
        });

    return false;
}
