// Play the reel's music to the earring's own firmware and note how brightly each LED lit in every video frame.
//   node drive.cjs beat.wav out.json [loudness]        30 frames a second, 90 LEDs
const fs = require('fs'), path = require('path');
const Halo = require('../../../firmware/emulator/halo-emu.js');
const [wav, out, gain = '.2'] = process.argv.slice(2);
const raw = fs.readFileSync(wav), pcm = new Int16Array(raw.buffer.slice(raw.byteOffset + 44)), n = pcm.length >> 1;
const track = Float32Array.from({length: n}, (_, i) => (pcm[2 * i] + pcm[2 * i + 1]) / 65536);
let seed = 90; Math.random = () => (seed = Math.imul(1664525, seed) + 1013904223 >>> 0) / 4294967296;   // the same film every time
const h = new Halo(new Uint8Array(fs.readFileSync(path.join(__dirname, '../../live/halo-fw.bin'))));
h.gravity(0, -62, 8);
h.sound = t => (t < 3 ? track[Math.floor((t + 3.5625 - 3) * 48000) % n] || 0 : track[Math.floor((t - 3) * 48000)] || 0) * +gain;
h.run(3); h.take();
const frames = Array.from({length: Math.round(n / 1600)}, () => { h.run(1 / 30); if (h.unknown) throw Error('unsupported instruction'); return Array.from(h.take(), v => +v.toFixed(4)); });
fs.writeFileSync(out, JSON.stringify(frames));
console.log(gain, frames.map(f => f.filter(v => v > .05).length).join(' '));
