// Compares a screenshot of the app with the Figma reference, for the whole image and for each section.
// Usage: node compare.mjs <reference.png> <screenshot.png> [name=x,y,width,height ...]
// Needs Node 18 or later and no packages. Sections use the pixels of the screenshot.
import { readFileSync } from 'node:fs';
import { inflateSync } from 'node:zlib';

const THRESHOLD = 32;
const CHANNELS = { 0: 1, 2: 3, 3: 1, 4: 2, 6: 4 };

function fail(message) {
  console.error(message);
  process.exit(1);
}

// Decodes an 8-bit, non-interlaced PNG to RGB on a white background.
function readPng(file) {
  const data = readFileSync(file);
  if (data.toString('latin1', 1, 4) !== 'PNG') fail(`${file} is not a PNG file. Save the image as PNG.`);
  const idat = [];
  let header, palette, alpha;
  for (let at = 8; at < data.length;) {
    const size = data.readUInt32BE(at);
    const type = data.toString('latin1', at + 4, at + 8);
    const body = data.subarray(at + 8, at + 8 + size);
    if (type === 'IHDR') header = body;
    if (type === 'PLTE') palette = body;
    if (type === 'tRNS') alpha = body;
    if (type === 'IDAT') idat.push(body);
    at += size + 12;
  }
  const width = header.readUInt32BE(0),
    height = header.readUInt32BE(4),
    color = header[9];
  if (header[8] !== 8 || header[12] !== 0)
    fail(
      `${file} is a ${header[8]}-bit${header[12] ? ' interlaced' : ''} PNG. Use an 8-bit PNG that is not interlaced.`,
    );

  const bpp = CHANNELS[color],
    stride = width * bpp;
  const raw = inflateSync(Buffer.concat(idat));
  const rows = Buffer.alloc(stride * height);
  for (let y = 0; y < height; y++) {
    const filter = raw[y * (stride + 1)];
    for (let x = 0; x < stride; x++) {
      const i = y * stride + x;
      const left = x >= bpp ? rows[i - bpp] : 0;
      const up = y ? rows[i - stride] : 0;
      const corner = x >= bpp && y ? rows[i - stride - bpp] : 0;
      let add = 0;
      if (filter === 1) add = left;
      if (filter === 2) add = up;
      if (filter === 3) add = (left + up) >> 1;
      if (filter === 4) {
        const p = left + up - corner;
        const a = Math.abs(p - left),
          b = Math.abs(p - up),
          c = Math.abs(p - corner);
        add = a <= b && a <= c ? left : b <= c ? up : corner;
      }
      rows[i] = raw[y * (stride + 1) + 1 + x] + add;
    }
  }

  // The one transparent color that a gray or RGB image can name.
  const key = alpha && (color === 0 ? [alpha[1]] : color === 2 ? [alpha[1], alpha[3], alpha[5]] : undefined);
  const rgb = new Float32Array(width * height * 3);
  for (let i = 0; i < width * height; i++) {
    const p = i * bpp;
    let r = rows[p],
      g = r,
      b = r,
      a = 255;
    if (color === 2 || color === 6) [g, b] = [rows[p + 1], rows[p + 2]];
    if (color === 3) [r, g, b, a] = [palette[r * 3], palette[r * 3 + 1], palette[r * 3 + 2], alpha?.[r] ?? 255];
    if (key && key.every((v, c) => v === rows[p + c])) a = 0;
    if (color === 4) a = rows[p + 1];
    if (color === 6) a = rows[p + 3];
    [r, g, b].forEach((v, c) => {
      rgb[i * 3 + c] = 255 + ((v - 255) * a) / 255;
    });
  }
  return { width, height, rgb };
}

// Scales an image down or up by averaging the source pixels under each target pixel.
function resize(image, width, height) {
  if (image.width === width && image.height === height) return image;
  const rgb = new Float32Array(width * height * 3);
  const sx = image.width / width,
    sy = image.height / height;
  for (let y = 0; y < height; y++)
    for (let x = 0; x < width; x++) {
      const x0 = Math.floor(x * sx),
        x1 = Math.max(x0 + 1, Math.floor((x + 1) * sx));
      const y0 = Math.floor(y * sy),
        y1 = Math.max(y0 + 1, Math.floor((y + 1) * sy));
      for (let c = 0; c < 3; c++) {
        let sum = 0;
        for (let v = y0; v < y1; v++) for (let u = x0; u < x1; u++) sum += image.rgb[(v * image.width + u) * 3 + c];
        rgb[(y * width + x) * 3 + c] = sum / ((x1 - x0) * (y1 - y0));
      }
    }
  return { width, height, rgb };
}

const [referenceFile, screenshotFile, ...sections] = process.argv.slice(2);
if (!screenshotFile) fail('Usage: node compare.mjs <reference.png> <screenshot.png> [name=x,y,width,height ...]');

const screenshot = readPng(screenshotFile);
const original = readPng(referenceFile);
const scale = original.width / screenshot.width;
const expected = Math.round(original.height / scale);
if (Math.abs(expected - screenshot.height) > 1) {
  fail(
    `The proportions differ: at ${screenshot.width}px wide the reference is ${expected}px high, and the screenshot is ${screenshot.height}px. Take the screenshot at the recorded width and height.`,
  );
}
const reference = resize(original, screenshot.width, screenshot.height);

function difference(left, top, width, height) {
  let count = 0;
  for (let y = top; y < top + height; y++)
    for (let x = left; x < left + width; x++) {
      const i = (y * screenshot.width + x) * 3;
      if ([0, 1, 2].some((c) => Math.abs(reference.rgb[i + c] - screenshot.rgb[i + c]) > THRESHOLD)) count++;
    }
  return `${((100 * count) / (width * height)).toFixed(2)}%`;
}

console.log(`page: ${difference(0, 0, screenshot.width, screenshot.height)}`);
for (const section of sections) {
  const [name, box = ''] = section.split('=');
  const [x, y, w, h] = box.split(',').map(Number);
  if (
    ![x, y, w, h].every(Number.isInteger) ||
    x < 0 ||
    y < 0 ||
    w < 1 ||
    h < 1 ||
    x + w > screenshot.width ||
    y + h > screenshot.height
  ) {
    fail(
      `Section "${section}" is not inside the ${screenshot.width}x${screenshot.height} screenshot. Use name=x,y,width,height in whole pixels.`,
    );
  }
  console.log(`${name}: ${difference(x, y, w, h)}`);
}
