import jwt from 'jsonwebtoken';

// In-memory store for demo purposes. Replace with a persistent store in production.
const refreshTokenStore = new Map<string, string>();

export function saveRefreshToken(userId: string, token: string) {
  refreshTokenStore.set(userId, token);
}

export function getRefreshToken(userId: string) {
  return refreshTokenStore.get(userId);
}

export function revokeRefreshToken(userId: string) {
  refreshTokenStore.delete(userId);
}

export function verifyRefreshToken(token: string) {
  const secret = process.env.REFRESH_TOKEN_SECRET ?? 'dev_refresh_secret';
  return jwt.verify(token, secret) as unknown as { sub: string };
}
