// Hidden browser text box used by NameInput.cs in WebGL builds.
// Unity cannot receive Korean input in WebGL, so the player types here and Unity reads the text every frame.
// (Keep this file in English: non-ASCII letters in a .jslib can break the WebGL build on Windows.)
mergeInto(LibraryManager.library, {

  // Creates the text box and moves the keyboard focus into it.
  NameInputOpen: function (text, maxLength) {
    var dialog = document.getElementById("unity-name-dialog");

    if (!dialog) {
      // Browsers block the focus outside the canvas while the game is in fullscreen.
      // A modal dialog is the exception, so the text box lives inside an invisible one.
      dialog = document.createElement("dialog");
      dialog.id = "unity-name-dialog";
      dialog.style.cssText = "width:1px;height:1px;padding:0;border:0;opacity:0;";
      dialog.innerHTML =
        "<style>#unity-name-dialog::backdrop { background: none; }</style>" +
        "<input id='unity-name-input' type='text' autocomplete='off' spellcheck='false' style='width:1px;height:1px;padding:0;border:0;'>";

      dialog.addEventListener("keydown", function (event) {
        // A key that is held down repeats. Only the first press counts.
        if (event.repeat) return;

        // While Korean is being composed, event.key can be "Process", so check event.code too.
        if (event.key === "Enter" || event.code === "Enter" || event.code === "NumpadEnter") {
          event.preventDefault();
          dialog.enterPressed = true;
        } else if (event.key === "Escape") {
          dialog.stopped = true;
        }
      });

      // While the dialog is open, every click on the page arrives here.
      dialog.addEventListener("mousedown", function () {
        dialog.stopped = true;
      });

      document.body.appendChild(dialog);
    }

    var input = document.getElementById("unity-name-input");

    dialog.enterPressed = false;
    dialog.stopped = false;
    input.maxLength = maxLength;
    input.value = UTF8ToString(text);

    if (dialog.showModal && !dialog.open) dialog.showModal();

    input.focus();
  },

  // Returns the text typed so far, including the letter that is still being composed.
  NameInputGetText: function () {
    var input = document.getElementById("unity-name-input");
    var value = input ? input.value : "";
    var size = lengthBytesUTF8(value) + 1;
    var buffer = _malloc(size);

    stringToUTF8(value, buffer, size);

    return buffer;
  },

  // Returns 1 once after Enter has been pressed.
  NameInputTakeEnter: function () {
    var dialog = document.getElementById("unity-name-dialog");

    if (!dialog || !dialog.enterPressed) return 0;

    dialog.enterPressed = false;

    return 1;
  },

  // Returns 0 after Escape, or after the player clicked somewhere.
  NameInputIsFocused: function () {
    var dialog = document.getElementById("unity-name-dialog");
    var input = document.getElementById("unity-name-input");

    return dialog && !dialog.stopped && document.activeElement === input ? 1 : 0;
  },

  NameInputClose: function () {
    var dialog = document.getElementById("unity-name-dialog");

    if (!dialog) return;

    // Closing gives the focus back to the canvas.
    if (dialog.open && dialog.close) dialog.close();

    dialog.parentNode.removeChild(dialog);
  }
});
