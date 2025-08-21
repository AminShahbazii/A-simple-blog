"use strict";
function ValidatePostForm(formId) {
    const form = document.getElementById(formId);
    if (!form)
        return false;
    const title = form.querySelector("#title-ts").value.trim();
    const content = form.querySelector("#content-ts").value.trim();
    const author = form.querySelector("#author-ts").value.trim();
    if (title.length < 5 || title.length > 100) {
        alert("عنوان باید بین ۵ تا ۱۰۰ کاراکتر باشد.");
        return false;
    }
    if (content.length < 50) {
        alert("محتوای پست باید حداقل ۵۰ کاراکتر باشد.");
        return false;
    }
    if (author && /\d/.test(author)) {
        alert("نام نویسنده نباید شامل عدد باشد.");
        return false;
    }
    return true;
}
document.addEventListener("DOMContentLoaded", () => {
    const createForm = document.querySelector("#create-form");
    createForm === null || createForm === void 0 ? void 0 : createForm.addEventListener("submit", (e) => {
        if (!ValidatePostForm("create-form")) {
            e.preventDefault();
        }
    });
    const editForm = document.querySelector("#edit-form");
    editForm === null || editForm === void 0 ? void 0 : editForm.addEventListener("submit", (e) => {
        if (!ValidatePostForm("edit-form")) {
            e.preventDefault();
        }
    });
});
