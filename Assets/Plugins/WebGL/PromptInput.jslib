mergeInto(LibraryManager.library, {
  LL_Prompt: function (messagePtr, currentPtr, maxLength) {
    var message = UTF8ToString(messagePtr);
    var current = UTF8ToString(currentPtr);
    var result = window.prompt(message, current);

    if (result === null || result === undefined) {
      result = current;
    }

    result = String(result).slice(0, maxLength);

    var size = lengthBytesUTF8(result) + 1;
    var buffer = _malloc(size);
    stringToUTF8(result, buffer, size);
    return buffer;
  }
});