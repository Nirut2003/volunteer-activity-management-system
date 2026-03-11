// SweetAlert: Success
if (successMessage !== null && successMessage !== "") {
    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: 'success',
        title: successMessage,
        showConfirmButton: false,
        timer: 2000
    });
}

// SweetAlert: Error
if (errorMessage !== null && errorMessage !== "") {
    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: 'error',
        title: errorMessage,
        timer: 2500
    });
}
