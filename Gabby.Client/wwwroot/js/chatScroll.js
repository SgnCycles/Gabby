window.scrollChatToBottom = () => {
  let chatMessageContainer = document.querySelector(".chatMessageContainer");
  chatMessageContainer.scrollTop = chatMessageContainer.scrollHeight;
}