// ---------- Global page loader helpers ----------
const PageLoader = {
    el: null,
    counter: 0,
    init() { this.el = document.getElementById('pageLoader'); },
    show() {
        this.counter++;
        if (this.el) this.el.classList.add('active');
    },
    hide() {
        this.counter = Math.max(0, this.counter - 1);
        if (this.counter === 0 && this.el) this.el.classList.remove('active');
    }
};

document.addEventListener('DOMContentLoaded', () => PageLoader.init());

// Automatically show/hide the page loader for every axios request
if (window.axios) {
    axios.interceptors.request.use((config) => {
        PageLoader.show();
        return config;
    }, (error) => {
        PageLoader.hide();
        return Promise.reject(error);
    });

    axios.interceptors.response.use((response) => {
        PageLoader.hide();
        return response;
    }, (error) => {
        PageLoader.hide();
        return Promise.reject(error);
    });
}
