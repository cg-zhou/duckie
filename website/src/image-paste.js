export function enableImagePaste(filePicker) {
  document.addEventListener('paste', function (event) {
    if (filePicker.closest('[hidden]') || event.defaultPrevented || filePicker.disabled) return;
    if (event.target instanceof Element && event.target.closest('input:not([type=range]):not([type=checkbox]), textarea, [contenteditable]')) return;
    const file = Array.from(event.clipboardData?.items || [])
      .filter(function (item) { return item.kind === 'file'; })
      .map(function (item) { return item.getAsFile(); })
      .find(function (item) { return item && item.type.startsWith('image/'); });
    if (file && filePicker.loadFile(file)) event.preventDefault();
  });
}
