// 64 characters without look-alikes (I, O, l, o, 0, 1). 256 divides by 64, so each is equally likely.
const alphabet = 'ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789#@$%&*!?'

export const generatePassword = (length = 14) =>
  Array.from(crypto.getRandomValues(new Uint8Array(length)), (byte) => alphabet[byte % alphabet.length]).join('')
