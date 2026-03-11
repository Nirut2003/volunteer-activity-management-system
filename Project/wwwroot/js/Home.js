document.addEventListener('DOMContentLoaded', function () {
    // Slider
    const slides = document.querySelectorAll('.slider-container img');
    const overlay = document.querySelector('.hero-text-overlay');
    let currentSlide = 0;
    const slideTexts = [
        { title: "ยินดีต้อนรับสู่ IT MJU", desc: "ข่าวสารและกิจกรรมล่าสุด" },
        { title: "Campus Life", desc: "กิจกรรมและภาพบรรยากาศมหาวิทยาลัย" },
        { title: "ร่วมสนุกกับกิจกรรม", desc: "กิจกรรมเสริมหลักสูตรสำหรับนักศึกษา" }
    ];

    function showSlide(index) {
        slides.forEach((s, i) => s.classList.toggle('active', i === index));
        if (overlay && slideTexts[index]) {
            overlay.querySelector('h2').textContent = slideTexts[index].title;
            overlay.querySelector('p').textContent = slideTexts[index].desc;
        }
    }

    setInterval(() => {
        currentSlide = (currentSlide + 1) % slides.length;
        showSlide(currentSlide);
    }, 5000);

    // SweetAlert2
    const successMessage = document.body.dataset.success;
    const errorMessage = document.body.dataset.error;

    if (successMessage) {
        Swal.fire({
            toast: true,
            position: 'top-end',
            icon: 'success',
            title: successMessage,
            showConfirmButton: false,
            timer: 2000,
            timerProgressBar: true
        });
    }
    if (errorMessage) {
        Swal.fire({
            toast: true,
            position: 'top-end',
            icon: 'error',
            title: errorMessage,
            showConfirmButton: true
        });
    }
    document.addEventListener('DOMContentLoaded', function () {
        const slides = document.querySelectorAll('.slider-container img');
        const overlay = document.querySelector('.hero-text-overlay');
        let currentSlide = 0;

        const slideTexts = [
            { title: "ยินดีต้อนรับสู่ IT MJU", desc: "ข่าวสารและกิจกรรมล่าสุด" },
            { title: "Campus Life", desc: "กิจกรรมและภาพบรรยากาศมหาวิทยาลัย" },
            { title: "ร่วมสนุกกับกิจกรรม", desc: "กิจกรรมเสริมหลักสูตรสำหรับนักศึกษา" }
        ];

        function showSlide(index) {
            slides.forEach((s, i) => s.classList.toggle('active', i === index));
            if (overlay && slideTexts[index]) {
                overlay.querySelector('h2').textContent = slideTexts[index].title;
                overlay.querySelector('p').textContent = slideTexts[index].desc;
            }
        }

        setInterval(() => {
            currentSlide = (currentSlide + 1) % slides.length;
            showSlide(currentSlide);
        }, 5000);
    });
});
