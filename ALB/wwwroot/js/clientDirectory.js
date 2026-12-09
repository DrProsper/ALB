export async function download(fileName, contentType, content) {
    const blob = new Blob([await content.arrayBuffer()], { type: contentType ?? "application/octet-stream" });
    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = fileName;
    link.click();
    window.setTimeout(() => URL.revokeObjectURL(url), 1000);
}

export async function printLabels(title, recipient, destination, labels) {
    const frame = document.createElement("iframe");
    frame.style.cssText = "position:fixed;right:0;bottom:0;width:1px;height:1px;border:0";
    document.body.append(frame);
    const page = frame.contentDocument;
    page.title = title;
    const style = page.createElement("style");
    style.textContent = "@page {margin:5mm} body{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));margin:0;font:9pt Arial,sans-serif} article{display:grid;grid-template-columns:auto 1fr;align-content:start;column-gap:2mm;padding:3mm;min-height:35.5mm;box-sizing:border-box;break-inside:avoid;white-space:pre-line;overflow-wrap:anywhere}";
    page.head.append(style);
    for (const [name, job, organization, address] of labels) {
        const label = page.createElement("article");
        for (const [caption, value] of [[recipient, name], ["", job], ["", organization], [destination, address]]) {
            const heading = page.createElement("span");
            heading.textContent = caption;
            const content = page.createElement("span");
            content.textContent = value ?? "";
            label.append(heading, content);
        }
        page.body.append(label);
    }
    try { frame.contentWindow.focus(); frame.contentWindow.print(); }
    finally { window.setTimeout(() => frame.remove(), 1000); }
}
