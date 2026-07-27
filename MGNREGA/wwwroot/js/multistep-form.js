(function () {
    const form = document.getElementById('wizardForm');
    const script = document.currentScript;
    const totalSteps = 4; // 3 data steps + 1 review step

    let currentStep = parseInt(script.dataset.currentStep || '1', 10);
    if (currentStep > totalSteps) currentStep = totalSteps;
    if (currentStep < 1) currentStep = 1;

    // Wire up the anti-forgery token for every Axios request
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    if (tokenInput) {
        axios.defaults.headers.common['RequestVerificationToken'] = tokenInput.value;
    }

    const loader = document.getElementById('pageLoader');
    const showLoader = () => loader.classList.add('active');
    const hideLoader = () => loader.classList.remove('active');

    const btnBack = document.getElementById('btnBack');
    const btnNext = document.getElementById('btnNext');
    const btnSubmit = document.getElementById('btnSubmit');

    function updateStepper() {
        document.querySelectorAll('.step-item').forEach(item => {
            const step = parseInt(item.dataset.step, 10);
            item.classList.remove('active', 'completed');
            if (step < currentStep) item.classList.add('completed');
            else if (step === currentStep) item.classList.add('active');
        });
    }

    function showPanel(step) {
        document.querySelectorAll('.wizard-step').forEach(panel => {
            const panelStep = parseInt(panel.dataset.stepPanel, 10);
            panel.classList.toggle('d-none', panelStep !== step);
        });
        btnBack.classList.toggle('d-none', step === 1);
        btnNext.classList.toggle('d-none', step === totalSteps);
        btnSubmit.classList.toggle('d-none', step !== totalSteps);
        updateStepper();
        clearErrors();
    }

    function clearErrors() {
        document.querySelectorAll('.invalid-feedback').forEach(el => el.textContent = '');
        document.querySelectorAll('.is-invalid').forEach(el => el.classList.remove('is-invalid'));
        const alertBox = document.getElementById('formAlert');
        alertBox.classList.add('d-none');
        alertBox.textContent = '';
    }

    function showErrors(errors) {
        Object.entries(errors || {}).forEach(([field, messages]) => {
            const input = form.querySelector(`[name="${field}"]`);
            const feedback = form.querySelector(`.invalid-feedback[data-field="${field}"]`);
            if (input) input.classList.add('is-invalid');
            if (feedback) feedback.textContent = messages[0];
        });
    }

    function showAlert(message) {
        const alertBox = document.getElementById('formAlert');
        alertBox.textContent = message;
        alertBox.classList.remove('d-none');
    }

    function collectStepData(step) {
        const panel = form.querySelector(`[data-step-panel="${step}"]`);
        const data = {};
        panel.querySelectorAll('input, select, textarea').forEach(el => {
            if (el.name) data[el.name] = el.value;
        });
        return data;
    }

    async function saveStep(step) {
        clearErrors();
        const endpoints = { 1: '/MultiStepForm/SaveStep1', 2: '/MultiStepForm/SaveStep2', 3: '/MultiStepForm/SaveStep3' };
        const url = endpoints[step];
        if (!url) return true; // no server call needed for the review step

        const data = collectStepData(step);
        showLoader();
        try {
            const res = await axios.post(url, data);
            return !!res.data.success;
        } catch (err) {
            if (err.response && err.response.status === 400) {
                const body = err.response.data;
                showErrors(body.errors);
                showAlert(body.message || 'Please fix the highlighted errors.');
            } else {
                showAlert('Something went wrong. Please try again.');
            }
            return false;
        } finally {
            hideLoader();
        }
    }

    async function loadReview() {
        showLoader();
        try {
            const res = await axios.get('/MultiStepForm/GetReview');
            const d = res.data.data;
            const container = document.getElementById('reviewContainer');
            container.innerHTML = `
                <h6 class="text-primary mb-2"><i class="bi bi-person-fill"></i> Personal Info</h6>
                <div class="review-row"><span class="label">Name</span><span class="value">${escapeHtml(d.firstName)} ${escapeHtml(d.lastName)}</span></div>
                <div class="review-row"><span class="label">Email</span><span class="value">${escapeHtml(d.email)}</span></div>
                <div class="review-row"><span class="label">Phone</span><span class="value">${escapeHtml(d.phone)}</span></div>

                <h6 class="text-primary mt-4 mb-2"><i class="bi bi-house-door-fill"></i> Address</h6>
                <div class="review-row"><span class="label">Address</span><span class="value">${escapeHtml(d.addressLine1)} ${escapeHtml(d.addressLine2)}</span></div>
                <div class="review-row"><span class="label">City / State</span><span class="value">${escapeHtml(d.city)}, ${escapeHtml(d.state)}</span></div>
                <div class="review-row"><span class="label">Postal Code</span><span class="value">${escapeHtml(d.postalCode)}</span></div>
                <div class="review-row"><span class="label">Country</span><span class="value">${escapeHtml(d.country)}</span></div>

                <h6 class="text-primary mt-4 mb-2"><i class="bi bi-shield-lock-fill"></i> Account</h6>
                <div class="review-row"><span class="label">Username</span><span class="value">${escapeHtml(d.username)}</span></div>
                <div class="review-row"><span class="label">Security Question</span><span class="value">${escapeHtml(d.securityQuestion)}</span></div>
            `;
        } catch (err) {
            showAlert('Could not load the review summary.');
        } finally {
            hideLoader();
        }
    }

    function escapeHtml(value) {
        if (value === null || value === undefined) return '';
        return String(value)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;');
    }

    // ===== Navigation events =====
    btnNext.addEventListener('click', async () => {
        const ok = await saveStep(currentStep);
        if (!ok) return;

        currentStep++;
        if (currentStep === totalSteps) await loadReview();
        showPanel(currentStep);
    });

    btnBack.addEventListener('click', () => {
        if (currentStep > 1) currentStep--;
        showPanel(currentStep);
    });

    btnSubmit.addEventListener('click', async () => {
        if (!document.getElementById('confirmCheck').checked) {
            showAlert('Please confirm your information before submitting.');
            return;
        }
        showLoader();
        try {
            const res = await axios.post('/MultiStepForm/Submit');
            if (res.data.success) {
                document.querySelector('.card-body').innerHTML = `
                    <div class="text-center py-5">
                        <i class="bi bi-check-circle-fill text-success" style="font-size:3rem;"></i>
                        <h3 class="mt-3">Thank you!</h3>
                        <p class="text-muted">Your registration has been submitted successfully.</p>
                    </div>`;
            }
        } catch (err) {
            showAlert(err.response?.data?.message || 'Submission failed. Please try again.');
        } finally {
            hideLoader();
        }
    });

    // Allow clicking a completed step in the stepper to jump back to it
    document.querySelectorAll('.step-item').forEach(item => {
        item.addEventListener('click', () => {
            const step = parseInt(item.dataset.step, 10);
            if (step < currentStep) {
                currentStep = step;
                showPanel(currentStep);
            }
        });
    });

    // ===== Init: resume at whatever step the DB says the user reached =====
    showPanel(currentStep);
    if (currentStep === totalSteps) loadReview();
})();
