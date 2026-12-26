export interface Picture {
  width: number;
  height: number;
  /** Red, green, blue, 255 for each pixel, row by row from the top. */
  pixels: Uint8ClampedArray<ArrayBuffer>;
}

/**
 * Reads one of the original pictures: 16 colours, not compressed, bottom row first.
 * The file is read here and not through a canvas, because some browsers change the pixels
 * they give back, to stop tracking. The marker colours then no longer match exactly.
 */
export function readBmp(file: ArrayBuffer): Picture {
  const d = new DataView(file);
  const [start, header, width, height] = [10, 14, 18, 22].map((at) => d.getInt32(at, true)) as [number, number, number, number];
  if (d.getUint16(0) !== 0x424d || d.getUint16(28, true) !== 4 || d.getUint32(30, true) !== 0 || width < 1 || height < 1)
    throw new Error("Not a 16-colour picture");
  const pixels = new Uint8ClampedArray(width * height * 4);
  const row = Math.ceil(width / 8) * 4;
  for (let y = 0; y < height; y++)
    for (let x = 0; x < width; x++) {
      const pair = d.getUint8(start + (height - 1 - y) * row + (x >> 1));
      const colour = 14 + header + 4 * (x % 2 ? pair & 15 : pair >> 4);
      pixels.set([d.getUint8(colour + 2), d.getUint8(colour + 1), d.getUint8(colour), 255], (y * width + x) * 4);
    }
  return { width, height, pixels };
}
