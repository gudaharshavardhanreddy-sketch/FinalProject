$(document).ready(function () {

    // 1. Show/Hide Register Link
    $('#userRole').on('change', function () {
        if ($(this).val() === 'customer') {
            $('#registerSection').slideDown();
        } else {
            $('#registerSection').slideUp();
        }
    });

    // 2. Handle Login Redirection
    $('#unifiedLoginForm').on('submit', function (e) {
        e.preventDefault();

        const username = $('#username').val();
        const password = $('#password').val();
        const role = $('#userRole').val();

        if (!role) {
            alert("Please select your role first.");
            return;
        }

        if (username && password) {
            console.log(`Logging in as ${role}...`);

            // --- UPDATED FOR ASP.NET MVC ROUTES ---
            if (role === 'customer') {
                window.location.href = '/Home/Booking'; 
            } else if (role === 'driver') {
                window.location.href = '/Home/DriverDashboard';
            } else if (role === 'manager') {
                window.location.href = '/Home/ManagerDashboard';
            } else if (role === 'admin') {
                window.location.href = '/Home/AdminDashboard';
            }
        } else {
            alert("Please enter both username and password.");
        }
    });
});