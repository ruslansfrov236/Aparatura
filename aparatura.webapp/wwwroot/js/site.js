document.addEventListener("DOMContentLoaded", () => {

    // Toast
    const toast = document.getElementById("toast-data");

    if (toast) {
        const { type, title, message } = toast.dataset;

        if (typeof iziToast[type] === "function") {
            iziToast[type]({
                title,
                message,
                position: "topRight",
                timeout: 5000
            });
        }
    }

    // Header Animation
    const bars = document.querySelectorAll(".animasiya-header > div");

    if (bars.length) {

        const heights = Array.from(bars, () => 20 + Math.random() * 20);

        function animateBars() {

            bars.forEach((bar, i) => {

                heights[i] += (Math.random() - 0.5) * 12;

                if (heights[i] < 4) heights[i] = 4;
                if (heights[i] > 50) heights[i] = 50;

                bar.style.height = `${heights[i]}px`;
            });

            setTimeout(() => requestAnimationFrame(animateBars), 70);
        }

        animateBars();
    }

    // Progress Bar
    const progress = document.querySelector(".progress");

    if (progress) {

        const container = progress.parentElement;

        progress.style.width = "0%";
        progress.style.transition = "width 1.5s ease";

        const progressObserver = new IntersectionObserver((entries) => {

            if (entries[0].isIntersecting) {

                progress.style.width = `${progress.dataset.width}%`;
                progressObserver.unobserve(container);
            }

        }, {
            threshold: 0.1
        });

        progressObserver.observe(container);
    }


    const product = document.querySelector(".product");
    const productUrl = document.querySelector(".product-url");

    const search = document.querySelector(".search");
    const searchUrl = document.querySelector(".search-url");

    if (product && productUrl && search && searchUrl) {

        productUrl.addEventListener("click", () => {

            const isOpen = product.style.opacity === "1";

            product.style.opacity = isOpen ? "0" : "1";
            product.style.height = isOpen ? "0px" : "auto";

            search.style.opacity = "0";
            search.style.height = "0px";
        });

        searchUrl.addEventListener("click", () => {

            const isOpen = search.style.opacity === "1";

            search.style.opacity = isOpen ? "0" : "1";
            search.style.height = isOpen ? "0px" : "auto";

            product.style.opacity = "0";
            product.style.height = "0px";
        });
    }
    
    
});