const nav = document.getElementById("siteNav");
const toggle = document.getElementById("navToggle");
const links = document.getElementById("navLinks");

toggle.addEventListener("click", () => {
  nav.classList.toggle("open");
});

// Bấm vào link thì tự đóng menu (mobile)
links.addEventListener("click", (e) => {
  if (e.target.tagName === "A") nav.classList.remove("open");
});
