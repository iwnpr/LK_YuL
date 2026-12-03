function createInputMask(input) {
    return new IMask(input, { mask: input.dataset.format });
}

window.mask = () => {
    document.querySelectorAll("[data-format]:not([data-calendar-input])").forEach(createInputMask);
};

window.maskedDateInput = (() => {
    const fields = new WeakMap();

    function init(container) {
        if (fields.has(container)) {
            return;
        }

        const input = container.querySelector("[data-calendar-input]");
        const picker = container.querySelector('input[type="date"]');
        const mask = createInputMask(input);
        fields.set(container, { mask, picker });

        container.querySelector("button").addEventListener("click", () => {
            const [day, month, year] = mask.value.split(".");
            picker.value = mask.masked.isComplete ? `${year}-${month}-${day}` : "";

            if (typeof picker.showPicker === "function") {
                picker.showPicker();
            } else {
                picker.focus();
                picker.click();
            }
        });

        function syncSelectedDate() {
            const [year, month, day] = picker.value.split("-");
            mask.value = picker.value ? `${day}.${month}.${year}` : "";
        }

        picker.addEventListener("input", syncSelectedDate);
        picker.addEventListener("change", syncSelectedDate);
    }

    return {
        init,
        getValue(container) {
            return fields.get(container).mask.value;
        },
        clear(container) {
            const { mask, picker } = fields.get(container);
            mask.value = "";
            picker.value = "";
        }
    };
})();

function AddStyle(){
	var elem = document.getElementById('html');
	elem.style.cssText = 'width: 100%; overflow: scroll !important; overflow-x: hidden !important; background: #F7F9F9;';
}
