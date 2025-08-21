function ValidatePostForm(formId: string): boolean {
    const form = document.getElementById(formId) as HTMLFormElement

    if (!form) 
        return false

    const title = (form.querySelector("#title-ts") as HTMLInputElement).value.trim()
    const content = (form.querySelector("#content-ts")  as HTMLTextAreaElement).value.trim()
    const author = (form.querySelector("#author-ts") as HTMLInputElement).value.trim()



    if (title.length < 5 || title.length > 100)
    {
        alert("عنوان باید بین ۵ تا ۱۰۰ کاراکتر باشد.")
        return false;
    }

    if (content.length < 50)
    {
        alert("محتوای پست باید حداقل ۵۰ کاراکتر باشد.")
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
    createForm?.addEventListener("submit", (e) => {
        if (!ValidatePostForm("create-form")) {
            e.preventDefault()
        }
    })

    const editForm = document.querySelector("#edit-form")
    editForm?.addEventListener("submit", (e) => {
        if (!ValidatePostForm("edit-form")) {
            e.preventDefault()
        }
    })
})