(function () {
    'use strict';

    const form = document.getElementById('entryForm');
    if (!form) return; // not on the wizard page

    const totalSteps = 5;
    let currentStep = parseInt(document.getElementById('CurrentStep').value || '1', 10);

    const stepPanes = document.querySelectorAll('.step-pane');
    const stepItems = document.querySelectorAll('.step-item');
    const btnBack = document.getElementById('btnBack');
    const btnNext = document.getElementById('btnNext');
    const btnSaveDraft = document.getElementById('btnSaveDraft');
    const statusBadge = document.getElementById('statusBadge');

    function renderStep() {
        stepPanes.forEach(p => {
            p.classList.toggle('active', parseInt(p.dataset.step, 10) === currentStep);
        });
        stepItems.forEach(item => {
            const s = parseInt(item.dataset.step, 10);
            item.classList.toggle('active', s === currentStep);
            item.classList.toggle('done', s < currentStep);
        });

        btnBack.classList.toggle('invisible', currentStep === 1);
        btnNext.innerHTML = currentStep === totalSteps
            ? '<i class="bi bi-send"></i> Submit'
            : 'Next <i class="bi bi-arrow-right"></i>';
    }

    // ---------- Toggle helpers for card / pill style selections ----------
    document.querySelectorAll('.scheme-card').forEach(card => {
        card.addEventListener('click', () => {
            document.querySelectorAll('.scheme-card').forEach(c => c.classList.remove('selected'));
            card.classList.add('selected');
            document.getElementById('Scheme').value = card.dataset.value;
        });
    });

    document.querySelectorAll('.fy-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.fy-btn').forEach(b => b.classList.remove('selected'));
            btn.classList.add('selected');
            document.getElementById('FinancialYear').value = btn.dataset.value;
        });
    });

    // Preselect existing values (edit / resume draft)
    (function preselect() {
        const scheme = document.getElementById('Scheme').value;
        if (scheme) {
            document.querySelectorAll('.scheme-card').forEach(c => {
                if (c.dataset.value === scheme) c.classList.add('selected');
            });
        }
        const fy = document.getElementById('FinancialYear').value;
        if (fy) {
            document.querySelectorAll('.fy-btn').forEach(b => {
                if (b.dataset.value === fy) b.classList.add('selected');
            });
        }
    })();

    // ---------- Photo preview (client-side only, dummy DB stores file name) ----------
    document.querySelectorAll('.photo-input').forEach(input => {
        input.addEventListener('change', (e) => {
            const file = e.target.files && e.target.files[0];
            const targetId = input.dataset.target;
            const hidden = document.getElementById(targetId);
            const box = document.querySelector(`.photo-box[data-for="${targetId}"]`);
            if (!file) return;

            hidden.value = file.name;
            const reader = new FileReader();
            reader.onload = (ev) => {
                box.innerHTML = `<img src="${ev.target.result}" alt="${file.name}" />`;
            };
            reader.readAsDataURL(file);
        });
    });

    // GPS capture (uses browser geolocation, purely client-side demo)
    const btnGps = document.getElementById('btnCaptureGps');
    if (btnGps) {
        btnGps.addEventListener('click', () => {
            if (!navigator.geolocation) {
                alert('Geolocation is not supported on this browser.');
                return;
            }
            PageLoader.show();
            navigator.geolocation.getCurrentPosition((pos) => {
                document.getElementById('GpsLat').value = pos.coords.latitude;
                document.getElementById('GpsLng').value = pos.coords.longitude;
                document.getElementById('GpsCaptured').value = 'true';
                document.getElementById('gpsStatus').innerHTML =
                    `<strong>Captured</strong><br><span class="text-muted">${pos.coords.latitude.toFixed(5)}, ${pos.coords.longitude.toFixed(5)}</span>`;
                PageLoader.hide();
            }, () => {
                alert('Unable to capture GPS location.');
                PageLoader.hide();
            });
        });
    }

    // ---------- Collect all form fields (across every step) into one object ----------
    function collectEntry() {
        const entry = {};
        form.querySelectorAll('[name]').forEach(el => {
            const name = el.name;
            let value = el.value;

            if (el.type === 'checkbox') {
                value = el.checked;
            } else if (el.type === 'number' && value !== '') {
                value = Number(value);
            } else if (el.dataset.type === 'bool') {
                value = value === 'true';
            }

            entry[name] = value;
        });
        return entry;
    }

    // ---------- Save current progress to the dummy DB via axios ----------
    async function saveProgress(action) {
        const entry = collectEntry();

        try {
            const res = await axios.post('/Entry/SaveProgress', {
                entry: entry,
                action: action,
                step: currentStep
            });

            if (res.data && res.data.success) {
                document.getElementById('Id').value = res.data.id;
                document.getElementById('Status').value = res.data.status;
                if (statusBadge) statusBadge.textContent = res.data.status;
                return true;
            }
            alert(res.data.message || 'Could not save. Please try again.');
            return false;
        } catch (err) {
            console.error(err);
            alert('Network error while saving. Please try again.');
            return false;
        }
    }

    btnSaveDraft.addEventListener('click', async () => {
        const ok = await saveProgress('draft');
        if (ok) {
            btnSaveDraft.innerHTML = '<i class="bi bi-check2"></i> Saved';
            setTimeout(() => { btnSaveDraft.innerHTML = 'Save Draft'; }, 1500);
        }
    });

    btnNext.addEventListener('click', async () => {
        const isLast = currentStep === totalSteps;
        const ok = await saveProgress(isLast ? 'submit' : 'next');
        if (!ok) return;

        if (isLast) {
            window.location.href = '/Entry/Index';
            return;
        }

        currentStep = Math.min(totalSteps, currentStep + 1);
        document.getElementById('CurrentStep').value = currentStep;
        renderStep();
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });

    btnBack.addEventListener('click', () => {
        currentStep = Math.max(1, currentStep - 1);
        document.getElementById('CurrentStep').value = currentStep;
        renderStep();
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });

    // Allow clicking a completed step circle to jump back to it
    stepItems.forEach(item => {
        item.addEventListener('click', () => {
            const s = parseInt(item.dataset.step, 10);
            if (s < currentStep) {
                currentStep = s;
                document.getElementById('CurrentStep').value = currentStep;
                renderStep();
            }
        });
    });

    renderStep();
})();
