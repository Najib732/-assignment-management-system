import { saveRefreshToken } from '@/lib/serverAuth';
import jwt from 'jsonwebtoken';

export async function POST(req: Request) {
  try {
    const body = await req.json();
    const { email, password } = body || {};
    if (!email || !password) return new Response('Missing credentials', { status: 400 });

    // Demo authentication: accept any credentials and infer role from email
    const role = email.includes('admin') ? 'Admin' : email.includes('teacher') ? 'Teacher' : 'Student';
    const user = { id: Date.now(), email, userTypeName: role };

    const accessSecret = process.env.ACCESS_TOKEN_SECRET ?? 'dev_access_secret';
    const refreshSecret = process.env.REFRESH_TOKEN_SECRET ?? 'dev_refresh_secret';

    const accessToken = jwt.sign({ sub: String(user.id), role }, accessSecret, { expiresIn: '15m' });
    const refreshToken = jwt.sign({ sub: String(user.id) }, refreshSecret, { expiresIn: '7d' });

    // persist refresh token server-side (demo in-memory)
    saveRefreshToken(String(user.id), refreshToken);

    const cookie = `refreshToken=${refreshToken}; HttpOnly; Path=/; Max-Age=${7 * 24 * 60 * 60}; SameSite=Lax; ${
      process.env.NODE_ENV === 'production' ? 'Secure' : ''
    }`;
    // Non-HttpOnly indicator cookie for client-side detection in dev
    const indicator = `hasRefresh=1; Path=/; Max-Age=${7 * 24 * 60 * 60}; SameSite=Lax; ${
      process.env.NODE_ENV === 'production' ? 'Secure' : ''
    }`;

    const headers = new Headers();
    headers.set('Content-Type', 'application/json');
    headers.append('Set-Cookie', cookie);
    headers.append('Set-Cookie', indicator);
    return new Response(JSON.stringify({ token: accessToken, user }), { status: 200, headers });
  } catch (err) {
    return new Response('Server error', { status: 500 });
  }
}
