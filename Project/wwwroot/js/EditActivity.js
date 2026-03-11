<script>
        // เก็บ ID ของรูปที่จะลบ
        let deletedImages = [];

        // ฟังก์ชันทำเครื่องหมายรูปที่จะลบ
        function markImageForDeletion(imageId) {
            Swal.fire({
                title: 'ยืนยันการลบรูปภาพ?',
                text: "รูปภาพนี้จะถูกลบเมื่อบันทึกการแก้ไข",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#3085d6',
                confirmButtonText: 'ลบ',
                cancelButtonText: 'ยกเลิก'
            }).then((result) => {
                if (result.isConfirmed) {
                    // เพิ่ม ID เข้า array
                    if (!deletedImages.includes(imageId)) {
                        deletedImages.push(imageId);
                        document.getElementById('deletedImageIds').value = deletedImages.join(',');
                    }

                    // เปลี่ยนสถานะรูปภาพ
                    const imageItem = document.querySelector(`[data-image-id="${imageId}"]`);
                    const img = imageItem.querySelector('img');
                    const deleteBtn = imageItem.querySelector('.delete-image-btn');

                    img.classList.add('deleted-image');
                    deleteBtn.innerHTML = '<i class="fas fa-undo"></i>';
                    deleteBtn.onclick = () => unmarkImageForDeletion(imageId);
                    deleteBtn.title = 'ยกเลิกการลบ';
                    deleteBtn.style.background = 'rgba(40, 167, 69, 0.9)';

                    // เพิ่ม overlay
                    const overlay = document.createElement('div');
                    overlay.className = 'deleted-overlay';
                    overlay.textContent = 'จะถูกลบ';
                    imageItem.appendChild(overlay);

                    Swal.fire('ทำเครื่องหมายแล้ว', 'รูปภาพจะถูกลบเมื่อบันทึกการแก้ไข', 'success');
                }
            });
        }

        // ฟังก์ชันยกเลิกการลบรูป
        function unmarkImageForDeletion(imageId) {
            // ลบ ID ออกจาก array
            deletedImages = deletedImages.filter(id => id !== imageId);
            document.getElementById('deletedImageIds').value = deletedImages.join(',');

            // คืนสถานะรูปภาพ
            const imageItem = document.querySelector(`[data-image-id="${imageId}"]`);
            const img = imageItem.querySelector('img');
            const deleteBtn = imageItem.querySelector('.delete-image-btn');
            const overlay = imageItem.querySelector('.deleted-overlay');

            img.classList.remove('deleted-image');
            deleteBtn.innerHTML = '<i class="fas fa-times"></i>';
            deleteBtn.onclick = () => markImageForDeletion(imageId);
            deleteBtn.title = 'ลบรูปภาพนี้';
            deleteBtn.style.background = 'rgba(220, 53, 69, 0.9)';

            if (overlay) overlay.remove();

            Swal.fire('ยกเลิกแล้ว', 'รูปภาพจะไม่ถูกลบ', 'info');
        }

        // ฟังก์ชันแสดงตัวอย่างรูปภาพใหม่
        function previewImages(event) {
            var files = event.target.files;
            var imagePreviewContainer = document.getElementById('imagePreviewContainer');
            var imagePreviewList = document.getElementById('imagePreviewList');

            imagePreviewList.innerHTML = '';

            if (files.length > 0) {
                imagePreviewContainer.style.display = 'block';

                for (var i = 0; i < files.length; i++) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var img = document.createElement('img');
                        img.src = e.target.result;
                        img.style.maxWidth = '150px';
                        img.style.height = 'auto';
                        img.style.marginRight = '10px';
                        img.style.marginBottom = '10px';
                        img.style.border = '2px solid #28a745';
                        img.style.borderRadius = '8px';
                        imagePreviewList.appendChild(img);
                    }
                    reader.readAsDataURL(files[i]);
                }
            } else {
                imagePreviewContainer.style.display = 'none';
            }
        }

        // ฟังก์ชันยกเลิกรูปภาพใหม่
        function clearImagePreview() {
            var fileInput = document.getElementById('activityImage');
            var imagePreviewContainer = document.getElementById('imagePreviewContainer');
            var imagePreviewList = document.getElementById('imagePreviewList');

            fileInput.value = '';
            imagePreviewList.innerHTML = '';
            imagePreviewContainer.style.display = 'none';
        }
    </script>

    <script>
        // แสดงวันที่ พ.ศ. เมื่อโหลดหน้า
        window.addEventListener('DOMContentLoaded', function() {
            const startDateInput = document.getElementById('startDate');
            const regEndDateInput = document.getElementById('regEndDate');

            if (startDateInput.value) {
                showDateBE(startDateInput, 'startDateBE');
            }
            if (regEndDateInput.value) {
                showDateBE(regEndDateInput, 'regEndDateBE');
            }
        });

        // แสดงวันที่ พ.ศ.
        function showDateBE(input, displayId) {
            const display = document.getElementById(displayId);
            const dateValue = input.value;
            if (!dateValue) {
                display.textContent = '';
                return;
            }
            const parts = dateValue.split('-');
            const yearBE = parseInt(parts[0]) + 543;
            const formatted = `${parts[2]}/${parts[1]}/${yearBE}`;
            display.textContent = `วันที่เลือก (พ.ศ.): ${formatted}`;
        }
    </script>

    <script>
        const regexThaiEngNum = /^[A-Za-zก-๙0-9\s]+$/;

        // ฟังก์ชัน validate แต่ละช่อง
        function validateActivityName() {
            const value = document.getElementById('activityName').value.trim();
            const errorEl = document.getElementById('activityNameError');

            if (!value) {
                errorEl.textContent = 'กรุณากรอกชื่อกิจกรรม';
                return false;
            } else if (!regexThaiEngNum.test(value)) {
                errorEl.textContent = 'ต้องเป็นตัวอักษรภาษาไทย, อังกฤษ หรือ ตัวเลขเท่านั้น';
                return false;
            } else if (value.length < 8 || value.length > 255) {
                errorEl.textContent = 'ความยาวต้อง 8–255 ตัวอักษร';
                return false;
            } else {
                errorEl.textContent = '';
                return true;
            }
        }

        function validateActivityDetail() {
            const value = document.getElementById('activityDetail').value.trim();
            const errorEl = document.getElementById('activityDetailError');

            if (!value) {
                errorEl.textContent = 'กรุณากรอกรายละเอียดกิจกรรม';
                return false;
            } else if (value.length < 10 || value.length > 255) {
                errorEl.textContent = 'ความยาวต้อง 10–255 ตัวอักษร';
                return false;
            } else {
                errorEl.textContent = '';
                return true;
            }
        }

        function validateDonationType() {
            const value = document.getElementById('donationType').value.trim();
            const errorEl = document.getElementById('donationTypeError');

            if (!value) {
                errorEl.textContent = 'กรุณากรอกประเภทการบริจาค';
                return false;
            } else if (!regexThaiEngNum.test(value)) {
                errorEl.textContent = 'ต้องเป็นตัวอักษรภาษาไทย, อังกฤษ หรือ ตัวเลขเท่านั้น';
                return false;
            } else if (value.length < 5 || value.length > 255) {
                errorEl.textContent = 'ความยาวต้อง 5–255 ตัวอักษร';
                return false;
            } else {
                errorEl.textContent = '';
                return true;
            }
        }

        function validateDonationDetail() {
            const value = document.getElementById('donationDetail').value.trim();
            const errorEl = document.getElementById('donationDetailError');

            if (!value) {
                errorEl.textContent = 'กรุณากรอกรายละเอียดการบริจาค';
                return false;
            } else if (value.length < 10 || value.length > 255) {
                errorEl.textContent = 'ความยาวต้อง 10–255 ตัวอักษร';
                return false;
            } else {
                errorEl.textContent = '';
                return true;
            }
        }

        function validateLocation() {
            const value = document.getElementById('location').value.trim();
            const errorEl = document.getElementById('locationError');
            const regexLocation = /^[A-Za-zก-๙0-9. ]+$/;

            if (!value) {
                errorEl.textContent = 'กรุณากรอกสถานที่จัดกิจกรรม';
                return false;
            } else if (!regexLocation.test(value)) {
                errorEl.textContent = 'ต้องเป็นตัวอักษรภาษาไทย, อังกฤษ, ตัวเลข, จุด หรือเว้นวรรคเท่านั้น';
                return false;
            } else if (value.length < 10 || value.length > 255) {
                errorEl.textContent = 'ความยาวต้อง 10–255 ตัวอักษร';
                return false;
            } else {
                errorEl.textContent = '';
                return true;
            }
        }

        function validateStartDate() {
            const value = document.getElementById('startDate').value;
            const errorEl = document.getElementById('startDateError');

            if (!value) {
                errorEl.textContent = 'กรุณาเลือกวันที่เริ่มกิจกรรม';
                return false;
            } else {
                errorEl.textContent = '';
                return true;
            }
        }

        function validateRegEndDate() {
            const value = document.getElementById('regEndDate').value;
            const errorEl = document.getElementById('regEndDateError');

            if (!value) {
                errorEl.textContent = 'กรุณาเลือกวันหมดเขตการสมัคร';
                return false;
            } else {
                errorEl.textContent = '';
                return true;
            }
        }

        function validateDateRange() {
            const start = document.getElementById('startDate').value;
            const end = document.getElementById('regEndDate').value;
            const errorEl = document.getElementById('regEndDateError');

            if (!start || !end) {
                errorEl.textContent = '';
                return true;
            }

            const startDate = new Date(start);
            const endDate = new Date(end);

            if (endDate >= startDate) {
                errorEl.textContent = "วันที่หมดเขตการสมัครต้องอยู่ก่อนวันที่เริ่มกิจกรรม";
                return false;
            }

            errorEl.textContent = '';
            return true;
        }

        // Event listener ตรวจสอบ realtime
        document.getElementById('activityName').addEventListener('input', validateActivityName);
        document.getElementById('activityDetail').addEventListener('input', validateActivityDetail);
        document.getElementById('donationType').addEventListener('input', validateDonationType);
        document.getElementById('donationDetail').addEventListener('input', validateDonationDetail);
        document.getElementById('location').addEventListener('input', validateLocation);
        document.getElementById('startDate').addEventListener('change', function() {
            validateStartDate();
            validateDateRange();
        });
        document.getElementById('regEndDate').addEventListener('change', function() {
            validateRegEndDate();
            validateDateRange();
        });

        // Submit form
        document.getElementById('editActivityForm').addEventListener('submit', function (e) {
            let isValid = true;

            if (!validateActivityName()) isValid = false;
            if (!validateActivityDetail()) isValid = false;
            if (!validateDonationType()) isValid = false;
            if (!validateDonationDetail()) isValid = false;
            if (!validateLocation()) isValid = false;
            if (!validateStartDate()) isValid = false;
            if (!validateRegEndDate()) isValid = false;
            if (!validateDateRange()) isValid = false;

            // ตรวจสอบรูปภาพ (ไม่บังคับในหน้าแก้ไข เพราะอาจมีรูปเดิมอยู่แล้ว)
            const activityImage = document.getElementById('activityImage').files;
            if (activityImage && activityImage.length > 0) {
                let validExt = true;
                for (let i = 0; i < activityImage.length; i++) {
                    const ext = activityImage[i].name.split('.').pop().toLowerCase();
                    if (!['jpg', 'jpeg', 'png'].includes(ext)) {
                        validExt = false;
                        break;
                    }
                }
                if (!validExt) {
                    Swal.fire({
                        icon: 'error',
                        title: 'ไฟล์ไม่ถูกต้อง',
                        text: 'ไฟล์ต้องเป็น JPG, JPEG หรือ PNG เท่านั้น'
                    });
                    isValid = false;
                }
            }

            if (!isValid) {
                e.preventDefault();
                Swal.fire({
                    icon: 'error',
                    title: 'กรุณาตรวจสอบข้อมูล',
                    text: 'มีข้อมูลบางส่วนที่ไม่ถูกต้อง กรุณาแก้ไขก่อนบันทึก'
                });
            }
        });
    </script>
