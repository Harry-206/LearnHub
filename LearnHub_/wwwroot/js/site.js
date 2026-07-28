// LearnHub front-end script.
// Small mascot pop-up for a friendly Duolingo-inspired feel without copying any brand character.

document.addEventListener("DOMContentLoaded", function () {
    const mascotCards = document.querySelectorAll(".mascot-card");
    mascotCards.forEach(card => {
        card.addEventListener("click", () => {
            card.classList.add("wiggle");
            setTimeout(() => card.classList.remove("wiggle"), 700);
        });
    });
});
