const generateButton = document.getElementById("generate-description");

if (generateButton) {
    generateButton.addEventListener("click", async () => {
        const form = generateButton.closest("form");
        const title = form.querySelector('[name="Title"]').value.trim();
        const genreId = Number(form.querySelector('[name="GenreId"]').value);
        const releaseDate = form.querySelector('[name="ReleaseDate"]').value;
        const descriptionField = form.querySelector('[name="Description"]');
        const status = document.getElementById("description-status");
        const token = form.querySelector('[name="__RequestVerificationToken"]').value;

        if (!title || !Number.isInteger(genreId) || genreId < 1) {
            status.textContent = "Vui lòng nhập tên phim và mã thể loại hợp lệ trước.";
            status.className = "mt-2 text-danger";
            return;
        }

        generateButton.disabled = true;
        status.textContent = "Đang tạo gợi ý...";
        status.className = "mt-2 text-muted";

        try {
            const response = await fetch(generateButton.dataset.generateUrl, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token
                },
                body: JSON.stringify({
                    title,
                    genreId,
                    releaseDate: releaseDate || null
                })
            });

            const result = await response.json();
            if (!response.ok) {
                throw new Error(result.message || "Không thể tạo mô tả.");
            }

            descriptionField.value = result.description;
            status.textContent = "Đã tạo mô tả. Bạn có thể chỉnh sửa trước khi lưu.";
            status.className = "mt-2 text-success";
        } catch (error) {
            status.textContent = error.message || "Đã xảy ra lỗi khi tạo mô tả.";
            status.className = "mt-2 text-danger";
        } finally {
            generateButton.disabled = false;
        }
    });
}
