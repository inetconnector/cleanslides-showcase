import { readFile } from "node:fs/promises";
import { resolve, dirname } from "node:path";
import { fileURLToPath } from "node:url";

// CleanSlides v1.0.0 — Offline Node.js / Browser WebAssembly Demo
// Live browser playground: https://renderlabels.com/cleanslides/#playground
const __dirname = dirname(fileURLToPath(import.meta.url));
const samplePath = resolve(__dirname, "../../samples/inputs/board_deck.json");
const payload = await readFile(samplePath, "utf-8");

console.log(`CleanSlides v1.0.0 WASM Demo | Loaded ${payload.length} bytes`);
console.log("Place cleanslides_wasm.wasm from https://renderlabels.com/cleanslides/cleanslides-sdk-1.0.0.zip to invoke WebAssembly.instantiate() offline.");
