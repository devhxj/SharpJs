import { Create } from "./features/greetings.js";

const name = document.querySelector("#name");
const output = document.querySelector("output");
function greet() {
    output.value = Create(name.value);
}
name.addEventListener("input", greet);
name.addEventListener("focus", () => name.select());
window.addEventListener("pageshow", greet);
greet();

const switches = document.querySelectorAll(".switch");
const copyOutput = document.querySelector(".outputs .copy");
const language = document.querySelector("#language");
const translated = document.querySelectorAll("[data-en]");
const labels = {
    source: ["复制 C#", "Copy C#"],
    module: ["复制 JavaScript", "Copy JavaScript"],
    types: ["复制类型声明", "Copy type declarations"],
    commands: ["复制命令", "Copy commands"]
};
let english = false;
function setCopyLabel(button) {
    const label = labels[button.dataset.copy][Number(english)];
    button.setAttribute("aria-label", label);
    button.title = label;
}

for (const button of switches) {
    button.addEventListener("click", () => {
        for (const item of switches) {
            item.setAttribute("aria-pressed", item === button);
            document.getElementById(item.getAttribute("aria-controls")).hidden = item !== button;
        }
        copyOutput.dataset.copy = button.getAttribute("aria-controls");
        setCopyLabel(copyOutput);
    });
}

const notice = document.querySelector("#notice");
let timeout;
function announce(message) {
    notice.textContent = message;
    clearTimeout(timeout);
    timeout = setTimeout(() => { notice.textContent = ""; }, 2200);
}

for (const button of document.querySelectorAll(".copy")) {
    setCopyLabel(button);
    button.addEventListener("click", async () => {
        const block = document.getElementById(button.dataset.copy);
        try {
            await navigator.clipboard.writeText(block.textContent);
            const icon = button.querySelector("use");
            icon.setAttribute("href", "#done");
            setTimeout(() => icon.setAttribute("href", "#copy"), 1600);
            announce(english ? "Copied" : "已复制");
        } catch {
            const selection = window.getSelection();
            selection.selectAllChildren(block);
            announce(english ? "Text selected. Copy with your keyboard." : "已选中文本，请用快捷键复制");
        }
    });
}

function translate() {
    document.documentElement.lang = english ? "en" : "zh-CN";
    document.title = english ? "SharpJs · Compile C# to native JavaScript" : "SharpJs · 将 C# 编译成原生 JavaScript";
    for (const item of translated) {
        item.dataset.zh ??= item.textContent;
        item.textContent = english ? item.dataset.en : item.dataset.zh;
    }
    name.setAttribute("aria-label", english ? "Name" : "名字");
    for (const button of document.querySelectorAll(".copy")) setCopyLabel(button);
}

language.addEventListener("click", () => {
    english = !english;
    translate();
    try { localStorage.setItem("sharpjs.language", document.documentElement.lang); }
    catch { /* The selected language still applies to this page. */ }
});
try { english = localStorage.getItem("sharpjs.language") === "en"; }
catch { /* Storage is optional. */ }
if (english) translate();
