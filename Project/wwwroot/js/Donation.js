function previewImages(event) {
    var fileInput = document.getElementById('proof_of_tranfer');
    var imagePreviewContainer = document.getElementById('imagePreviewContainer');
    var imagePreviewList = document.getElementById('imagePreviewList');

    imagePreviewList.innerHTML = '';

    if (fileInput.files.length > 0) {
        imagePreviewContainer.classList.remove('d-none');

        for (var i = 0; i < fileInput.files.length; i++) {
            var reader = new FileReader();
            reader.onload = function (e) {
                var imgElement = document.createElement('img');
                imgElement.src = e.target.result;
                imagePreviewList.appendChild(imgElement);
            };
            reader.readAsDataURL(fileInput.files[i]);
        }
    } else {
        imagePreviewContainer.classList.add('d-none');
    }
}

function clearImagePreview() {
    var fileInput = document.getElementById('proof_of_tranfer');
    var imagePreviewList = document.getElementById('imagePreviewList');
    var imagePreviewContainer = document.getElementById('imagePreviewContainer');

    fileInput.value = '';
    imagePreviewList.innerHTML = '';
    imagePreviewContainer.classList.add('d-none');
}

function validateForm() {
    let isValid = true;
    document.querySelectorAll(".text-danger").forEach(span => span.textContent = "");

    const firstName = document.querySelector("input[name='Donator.Name']").value.trim();
    const lastName = document.querySelector("input[name='Donator.Surname']").value.trim();
    const taxID = document.querySelector("input[name='Donator.TaxId']").value.trim();
    const phone = document.querySelector("input[name='Donator.Phone']").value.trim();
    const email = document.querySelector("input[name='Donator.Email']").value.trim();
    const address = document.querySelector("textarea[name='Donator.Address']").value.trim();
    const amount = document.querySelector("input[name='Donation.DonationAmount']").value.trim();

    if (!/^[A-Za-zก-๙\s]{2,50}$/.test(firstName)) { alert("ชื่อไม่ถูกต้อง"); isValid = false; }
    if (!/^[A-Za-zก-๙\s]{2,50}$/.test(lastName)) { alert("นามสกุลไม่ถูกต้อง"); isValid = false; }
    if (!/^\d{13}$/.test(taxID)) { alert("เลขประจำตัวผู้เสียภาษีต้อง 13 หลัก"); isValid = false; }
    if (!/^\d{10}$/.test(phone)) { alert("เบอร์โทรศัพท์ต้อง 10 หลัก"); isValid = false; }
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) { alert("อีเมลไม่ถูกต้อง"); isValid = false; }
    if (address.length < 5) { alert("กรุณากรอกที่อยู่ให้ครบ"); isValid = false; }
    if (!/^\d+(\.\d{1,2})?$/.test(amount)) { alert("จำนวนเงินไม่ถูกต้อง"); isValid = false; }

    return isValid;
}
