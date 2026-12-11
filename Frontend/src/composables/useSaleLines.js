export function createEmptySaleForm() {
    return {
        clientId: "",
        paymentMethod: "Efectivo",
        amountReceived: "",
        paymentReference: "",
        notes: "",
        items: []
    };
}

function lineKey(line) {
    return line.serviceId ? `s-${line.serviceId}` : `p-${line.productId}`;
}

export function useSaleLines({ form, products, formError, selectedServiceId, selectedProductId }) {
    function addService() {
        const id = Number(selectedServiceId.value);
        if (!id || form.value.items.some((line) => line.serviceId === id)) return;
        form.value.items.push({ serviceId: id, productId: null, quantity: 1 });
        selectedServiceId.value = "";
    }

    function addProduct() {
        const id = Number(selectedProductId.value);
        if (!id || form.value.items.some((line) => line.productId === id)) return;
        form.value.items.push({ serviceId: null, productId: id, quantity: 1 });
        selectedProductId.value = "";
    }

    function addItemFromSelect() {
        if (selectedServiceId.value) addService();
        else if (selectedProductId.value) addProduct();
    }

    function changeQuantity(line, delta) {
        const current = form.value.items.find((item) => lineKey(item) === lineKey(line));
        if (!current) return;

        const next = current.quantity + delta;
        if (next < 1 || next > 10) return;

        if (current.productId) {
            const product = products().find((item) => item.id === current.productId);
            if (product && next > product.currentStock) {
                formError.value = `Stock insuficiente para "${product.name}". Disponible: ${product.currentStock}.`;
                return;
            }
        }

        current.quantity = next;
    }

    function removeLine(line) {
        form.value.items = form.value.items.filter((item) => lineKey(item) !== lineKey(line));
    }

    return { addItemFromSelect, changeQuantity, removeLine };
}
