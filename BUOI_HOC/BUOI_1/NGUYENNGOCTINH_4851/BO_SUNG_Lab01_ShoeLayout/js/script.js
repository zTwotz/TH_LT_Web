// Lab01 JS
// 1) Toggle menu (mobile)
// 2) Buy Now button demo (as in the lab's JavaScript intro section)

const MenuItems = document.getElementById("MenuItems");
if (MenuItems) MenuItems.style.maxHeight = "0px";

function menutoggle() {
  if (!MenuItems) return;
  MenuItems.style.maxHeight =
    MenuItems.style.maxHeight === "0px" ? "200px" : "0px";
}

function buyNow() {
  const question = confirm("Bạn muốn mua sản phẩm này?");
  if (question) {
    alert("Cảm ơn bạn đã chọn mua sản phẩm");
  }
}
