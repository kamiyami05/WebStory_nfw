// content/Layout/scripts.js

$(document).ready(function () {
    // Logic cho dropdown menu thể loại
    $('.category-menu').hover(function () {
        $(this).children('.dropdown-menu').stop(true, true).slideDown(200);
    }, function () {
        $(this).children('.dropdown-menu').stop(true, true).slideUp(200);
    });

    // Logic cho User Profile Dropdown
    $('.user-profile-menu').hover(function () {
        $(this).children('.user-dropdown-menu').stop(true, true).slideDown(200);
    }, function () {
        $(this).children('.user-dropdown-menu').stop(true, true).slideUp(200);
    });

    // Logic cho Carousel truyện đề xuất
    const carouselWrapper = document.querySelector("#recommendedStories");
    const prevBtn = document.getElementById("prevBtn");
    const nextBtn = document.getElementById("nextBtn");
    const storyCards = document.querySelectorAll("#recommendedStories .story-card");

    if (carouselWrapper && prevBtn && nextBtn && storyCards.length > 0) {
        let itemsPerView;
        let cardWidth;

        function recalculateCarouselDimensions() {
            if (window.innerWidth >= 1024) {
                itemsPerView = 5;
            } else if (window.innerWidth >= 768) {
                itemsPerView = 4;
            } else if (window.innerWidth >= 640) {
                itemsPerView = 3;
            } else {
                itemsPerView = 2;
            }

            const firstCard = storyCards[0];
            if (firstCard) {
                const cardStyle = window.getComputedStyle(firstCard);
                cardWidth = firstCard.offsetWidth + parseFloat(cardStyle.marginRight);
            } else {
                cardWidth = 216 + 12;
            }
        }

        let currentScrollIndex = 0;
        const totalItems = storyCards.length;

        function scrollToItem(index) {
            recalculateCarouselDimensions();

            currentScrollIndex = index;

            if (currentScrollIndex > totalItems - itemsPerView) {
                currentScrollIndex = 0;
            } else if (currentScrollIndex < 0) {
                currentScrollIndex = totalItems - itemsPerView;
            }

            const scrollPosition = currentScrollIndex * cardWidth;
            carouselWrapper.style.transform = `translateX(${-scrollPosition}px)`;
            updateButtonStates();
        }

        function updateButtonStates() {
            recalculateCarouselDimensions();

            if (totalItems <= itemsPerView) {
                prevBtn.disabled = true;
                nextBtn.disabled = true;
            } else {
                prevBtn.disabled = false;
                nextBtn.disabled = false;
            }
        }

        prevBtn.addEventListener("click", function () {
            scrollToItem(currentScrollIndex - 1);
            stopAutoSlide();
            startAutoSlide();
        });

        nextBtn.addEventListener("click", function () {
            scrollToItem(currentScrollIndex + 1);
            stopAutoSlide();
            startAutoSlide();
        });

        recalculateCarouselDimensions();
        updateButtonStates();
        scrollToItem(0);

        let autoSlideInterval;

        function startAutoSlide() {
            clearInterval(autoSlideInterval);
            if (totalItems > itemsPerView) {
                autoSlideInterval = setInterval(() => {
                    scrollToItem(currentScrollIndex + 1);
                }, 3000);
            }
        }

        function stopAutoSlide() {
            clearInterval(autoSlideInterval);
        }

        startAutoSlide();

        const carouselOuterContainer = document.querySelector(".carousel-container");
        if (carouselOuterContainer) {
            carouselOuterContainer.addEventListener("mouseenter", stopAutoSlide);
            carouselOuterContainer.addEventListener("mouseleave", startAutoSlide);
        }

        $(window).on('resize', function () {
            recalculateCarouselDimensions();
            scrollToItem(currentScrollIndex);
            updateButtonStates();
            startAutoSlide();
        });
    } else {
        console.warn("Carousel elements not found or not enough items for carousel to function. Disabling buttons.");
        if (prevBtn) prevBtn.disabled = true;
        if (nextBtn) nextBtn.disabled = true;
    }

    document.querySelectorAll(".history-item .delete-btn").forEach(button => {
        button.addEventListener("click", function () {
            const historyItem = this.closest(".history-item");
            if (historyItem) {
                const storyLink = historyItem.querySelector('a').href;
                const storyId = storyLink ? storyLink.split('/').pop() : null;

                if (storyId) {
                    console.log(`Attempting to delete story with ID: ${storyId}`);
                    historyItem.remove();
                    console.log("Truyện đã được xóa khỏi lịch sử (chỉ trên giao diện).");
                } else {
                    console.warn("Could not retrieve story ID for deletion.");
                }
            }
        });
    });
});
