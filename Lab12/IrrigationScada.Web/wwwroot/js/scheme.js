// Оновлення мнемосхеми: кожні 2 с запитує поточні значення датчиків
// і підсвічує датчик червоним (клас 'alarm'), якщо значення перевищує data-max.

(function () {
    const sensors = document.querySelectorAll('.sensor[data-topic]');

    async function refresh() {
        try {
            const response = await fetch('/Scheme/Values', { cache: 'no-store' });
            // ЛР №9: сеанс завершився — сервер перенаправив запит на Login (HTML замість JSON).
            // Перезавантажуємо сторінку, щоб користувач побачив форму входу.
            if (response.redirected) {
                window.location.reload();
                return;
            }
            if (!response.ok) return;
            const readings = await response.json();

            sensors.forEach(function (el) {
                const r = readings.find(function (x) { return x.topic === el.dataset.topic; });
                if (!r) return;

                el.querySelector('.sensor-value').textContent = Number(r.value).toFixed(2);

                const max = parseFloat(el.dataset.max);
                el.classList.toggle('alarm', r.value > max);
            });
        } catch (e) {
            console.warn('Не вдалося оновити значення', e);
        }
    }

    // Годинник і календар (з ЛР №7)
    function tick() {
        const now = new Date();
        document.getElementById('clock').textContent = now.toLocaleTimeString('uk-UA');
        document.getElementById('calendar').textContent = now.toLocaleDateString('uk-UA', {
            weekday: 'long', day: 'numeric', month: 'long', year: 'numeric'
        });
    }

    // ЛР №12: картки виконавчих механізмів (/Scheme/Actuators -> [{topic,isOn,reason,changedAtUtc}])
    function showActuator(a) {
        document.querySelectorAll(`.actuator[data-topic="${a.topic}"]`).forEach(function (el) {
            el.classList.toggle('on', a.isOn);
            el.classList.toggle('off', !a.isOn);
            el.querySelector('.state').textContent = a.isOn ? 'УВІМК' : 'ВИМК';
            el.querySelector('.changed').textContent =
                'з ' + new Date(a.changedAtUtc).toLocaleTimeString('uk-UA');   // додаткове завдання
            el.title = a.reason;
        });
    }

    async function refreshActuators() {
        try {
            const res = await fetch('/Scheme/Actuators', { cache: 'no-store' });
            if (res.redirected) {
                window.location.reload();
                return;
            }
            if (!res.ok) {
                throw new Error(`HTTP ${res.status}`);
            }
            const list = await res.json();
            list.forEach(showActuator);
        } catch (e) {
            console.error('Помилка оновлення механізмів', e);
        }
    }

    tick();
    refresh();
    refreshActuators();
    setInterval(tick, 1000);
    setInterval(refresh, 2000);
    setInterval(refreshActuators, 1000);
})();
