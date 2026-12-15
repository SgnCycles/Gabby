let chatInputFiled = document.querySelector(".messageInputField");

if (chatInputFiled) {
  chatInputFiled.addEventListener("keydown", function (e) {
    if (e.key === "Enter") {
      e.preventDefault();
    }
  });
}