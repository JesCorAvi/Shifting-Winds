mergeInto(LibraryManager.library, {
  ShiftingWinds_GetWasmHeapMB: function () {
    try {
      var byteLength = 0;
      if (typeof HEAP8 !== 'undefined' && HEAP8 && HEAP8.buffer) {
        byteLength = HEAP8.buffer.byteLength;
      } else if (typeof wasmMemory !== 'undefined' && wasmMemory && wasmMemory.buffer) {
        byteLength = wasmMemory.buffer.byteLength;
      }
      return Math.max(0, Math.round(byteLength / 1048576));
    } catch (e) {
      return -1;
    }
  },

  ShiftingWinds_ShowMemoryReload: function () {
    if (document.getElementById('shifting-winds-memory-reload')) {
      return;
    }

    var overlay = document.createElement('div');
    overlay.id = 'shifting-winds-memory-reload';
    overlay.style.cssText = [
      'position:fixed',
      'inset:0',
      'z-index:2147483647',
      'display:flex',
      'align-items:center',
      'justify-content:center',
      'background:rgba(12,16,24,0.92)',
      'color:#f8eed8',
      'font-family:Georgia,serif',
      'text-align:center',
      'padding:24px'
    ].join(';');

    overlay.innerHTML = [
      '<div style="max-width:560px;padding:28px 32px;border:1px solid rgba(240,173,78,0.55);border-radius:10px;background:rgba(20,28,38,0.96);">',
      '<div style="font-size:22px;letter-spacing:1px;margin-bottom:12px;">LIBERANDO MEMORIA / FREEING MEMORY</div>',
      '<div style="font-size:15px;line-height:1.55;color:#d8cdb8;">',
      'La partida se ha guardado automáticamente para evitar un cierre inesperado. La página se recargará en unos segundos.',
      '<br><br>',
      'Your game was saved automatically to prevent an unexpected close. The page will reload in a few seconds.',
      '</div>',
      '</div>'
    ].join('');

    document.body.appendChild(overlay);

    setTimeout(function () {
      window.location.reload();
    }, 3200);
  },

  ShiftingWinds_ReloadPage: function () {
    window.location.reload();
  }
});
