interface Post {
    id: number
    title: string
    content: string 
    author?:string
    createdAt:string
    isPublished:boolean
}

async function togglePostDetails(postId: number) {

    document.querySelectorAll("post-detils-").forEach(div => {
        (div as HTMLElement).innerHTML = ""
    })


    const container = document.getElementById(`post-details-${postId}`)

    if (!container) return 

    if (container.innerHTML.trim() !== "") {
        container.innerHTML = ""
        return
    }

    const response = await fetch(`/Post/GetPost?id=${postId}`)
    if (!response.ok)
    {
        alert("خطا در دریافت اطلاعات")
        return
    }

    const post: Post = await response.json()

    container.innerHTML = `
        <p>Author: ${post.author ?? "unknown"} </p>
        <p>Date: ${post.createdAt}</p>
        `;
    
}

document.addEventListener("DOMContentLoaded", () =>{
     document.querySelectorAll(".btn-details").forEach(btn => {
         btn.addEventListener("click", (e) => {
            const id = parseInt((e.target as HTMLElement).getAttribute("data-id")!)
             if (!id) return
             togglePostDetails(id)
        })
     })
})
