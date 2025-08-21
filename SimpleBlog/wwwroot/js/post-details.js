"use strict";
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
function togglePostDetails(postId) {
    return __awaiter(this, void 0, void 0, function* () {
        var _a, _b;
        document.querySelectorAll("post-detils-").forEach(div => {
            div.innerHTML = "";
        });
        const container = document.getElementById(`post-details-${postId}`);
        if (!container)
            return;
        if (container.innerHTML.trim() !== "") {
            container.innerHTML = "";
            return;
        }
        const response = yield fetch(`/Post/GetPost?id=${postId}`);
        if (!response.ok) {
            alert("خطا در دریافت اطلاعات");
            return;
        }
        const post = yield response.json();
        container.innerHTML = `
        <p>Author: ${(_a = post.author) !== null && _a !== void 0 ? _a : "unknown"} </p>
        <p>Date: ${post.createdAt}</p>
        <p>pub: ${(_b = post.isPublished) !== null && _b !== void 0 ? _b : "unknown"}</p>
        `;
    });
}
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".btn-details").forEach(btn => {
        btn.addEventListener("click", (e) => {
            const id = parseInt(e.target.getAttribute("data-id"));
            if (!id)
                return;
            togglePostDetails(id);
        });
    });
});
