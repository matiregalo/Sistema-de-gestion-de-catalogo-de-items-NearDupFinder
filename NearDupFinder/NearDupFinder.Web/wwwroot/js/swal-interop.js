window.swalInterop = {
    showLoading: function (title) {
        Swal.fire({
            title: title,
            allowOutsideClick: false,
            didOpen: () => {
                Swal.showLoading();
            }
        });
    },
    showSuccess: function (title, text) {
        Swal.fire({
            icon: 'success',
            title: title,
            text: text
        });
    },
    showError: function (title, text) {
        Swal.fire({
            icon: 'error',
            title: title,
            html: text
        });
    },
    showConfirm: (title, text, confirmButtonText) => {
        return Swal.fire({
            title: title,
            text: text,
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: confirmButtonText,
            cancelButtonText: 'Cancelar'
        }).then((result) => {
              return result.isConfirmed;
        });
    },
    close: function () {
        Swal.close();
    }


};
 