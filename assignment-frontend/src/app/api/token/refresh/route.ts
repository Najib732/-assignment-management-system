import { getRefreshToken, verifyRefreshToken } from '@/lib/serverAuth';
import jwt from 'jsonwebtoken';

export async function POST(req: Request) {
  try {
    const cookieHeader = req.headers.get('cookie') || '';
    const match = cookieHeader.match(/refreshToken=([^;]+)/);
    if (!match) return new Response('No refresh token', { status: 401 });

    const refreshToken = match[1];
    let payload: any;
    try {
      payload = verifyRefreshToken(refreshToken);
    } catch (e) {
      return new Response('Invalid refresh token', { status: 401 });
    }

    const stored = getRefreshToken(String(payload.sub));
    if (!stored || stored !== refreshToken) return new Response('Invalid refresh token', { status: 401 });

    // For demo purposes we don't have a user lookup; you should fetch user/role here
    const role = 'Student';

    const accessSecret = process.env.ACCESS_TOKEN_SECRET ?? 'dev_access_secret';
    const accessToken = jwt.sign({ sub: String(payload.sub), role }, accessSecret, { expiresIn: '15m' });

    // Also set indicator cookie so client knows a refresh token exists (non-HttpOnly)
    const indicator = `hasRefresh=1; Path=/; Max-Age=${7 * 24 * 60 * 60}; SameSite=Lax; ${
      process.env.NODE_ENV === 'production' ? 'Secure' : ''
    }`;
    const headers = new Headers();
    headers.set('Content-Type', 'application/json');
    headers.append('Set-Cookie', indicator);
    return new Response(JSON.stringify({ token: accessToken }), { status: 200, headers });
  } catch (err) {
    return new Response('Server error', { status: 500 });
  }
}
