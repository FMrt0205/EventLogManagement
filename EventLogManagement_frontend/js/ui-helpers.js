
function showToast(uzenet, tipus = 'siker') {
    var meglevo = document.getElementById('eto-toast');
    if (meglevo) meglevo.remove();

    var szin = tipus === 'siker' ? '#11723A' : '#e74c3c';
    var ikon = tipus === 'siker'
        ? '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2.5"><polyline points="20 6 9 17 4 12"></polyline></svg>'
        : '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="2.5"><line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line></svg>';

    var toast = document.createElement('div');
    toast.id = 'eto-toast';
    toast.setAttribute('style',
        'position:fixed;' +
        'bottom:30px;' +
        'right:30px;' +
        'background-color:' + szin + ';' +
        'color:white;' +
        'padding:16px 24px;' +
        'border-radius:50px;' +
        'font-family:Jost, Trebuchet MS, sans-serif;' +
        'font-weight:600;' +
        'font-size:15px;' +
        'display:flex;' +
        'align-items:center;' +
        'gap:10px;' +
        'box-shadow:0 8px 25px rgba(0,0,0,0.15);' +
        'z-index:99999;'
    );
    toast.innerHTML = ikon + '<span>' + uzenet + '</span>';
    document.body.appendChild(toast);

    setTimeout(function() {
        if (toast.parentNode) toast.remove();
    }, 4000);
}
function showModal(uzenet, igenCallback) {
    var meglevo = document.getElementById('eto-modal-overlay');
    if (meglevo) meglevo.remove();

    var overlay = document.createElement('div');
    overlay.id = 'eto-modal-overlay';
    overlay.style.cssText = `
        position: fixed;
        inset: 0;
        background: rgba(0,0,0,0.4);
        z-index: 9998;
        display: flex;
        align-items: center;
        justify-content: center;
        opacity: 0;
        transition: opacity 0.2s ease;
    `;

    var modal = document.createElement('div');
    modal.style.cssText = `
        background: #F8F5EF;
        border-radius: 25px;
        padding: 40px 50px;
        max-width: 420px;
        width: 90%;
        text-align: center;
        box-shadow: 0 20px 50px rgba(0,0,0,0.2);
        transform: scale(0.95);
        transition: transform 0.2s ease;
        font-family: 'Jost', 'Trebuchet MS', sans-serif;
    `;

    modal.innerHTML = `
        <div style="width:55px;height:55px;background:#fff3cd;border-radius:50%;display:flex;align-items:center;justify-content:center;margin:0 auto 20px;">
            <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="#BE9664" stroke-width="2.5"><path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"></path><line x1="12" y1="9" x2="12" y2="13"></line><line x1="12" y1="17" x2="12.01" y2="17"></line></svg>
        </div>
        <p style="font-weight:700;font-size:17px;color:#333;margin-bottom:10px;">Biztosan folytatod?</p>
        <p style="font-size:14px;color:#777;margin-bottom:30px;line-height:1.5;">${uzenet}</p>
        <div style="display:flex;gap:15px;justify-content:center;">
            <button id="modal-nem" style="padding:12px 30px;border-radius:50px;border:1px solid #E0DED7;background:white;font-weight:700;cursor:pointer;font-size:14px;font-family:inherit;">Mégsem</button>
            <button id="modal-igen" style="padding:12px 30px;border-radius:50px;border:none;background:#11723A;color:white;font-weight:700;cursor:pointer;font-size:14px;font-family:inherit;">Igen</button>
        </div>
    `;

    overlay.appendChild(modal);
    document.body.appendChild(overlay);

    setTimeout(() => {
        overlay.style.opacity = '1';
        modal.style.transform = 'scale(1)';
    }, 10);

    function bezar() {
        overlay.style.opacity = '0';
        modal.style.transform = 'scale(0.95)';
        setTimeout(() => overlay.remove(), 200);
    }

    document.getElementById('modal-nem').addEventListener('click', bezar);
    overlay.addEventListener('click', function(e) {
        if (e.target === overlay) bezar();
    });
    document.getElementById('modal-igen').addEventListener('click', function() {
        bezar();
        igenCallback();
    });
}