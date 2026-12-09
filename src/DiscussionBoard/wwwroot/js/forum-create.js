document.querySelectorAll('#editor').forEach(editorElement => {

    const form = editorElement.closest('form');
    const hiddenContent = form.querySelector('#hidden-content');

    const quill = new Quill(editorElement, {
        theme: 'snow'
    });

    form.addEventListener('submit', function () {
        hiddenContent.value = quill.root.innerHTML;
    });

});
