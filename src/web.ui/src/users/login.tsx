import React, { useState } from 'react';
import { api } from '../api/client';

async function loginWithPassword(email: string, password: string) {
    const { response } = await api.POST('/users/login', {
        body: {
            email,
            password
        }
    });
    console.log(response);
}

const Login: React.FC = () => {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    
    return (
        <>
            <section id="login">
                <div>
                    <h1>Login</h1>
                    <form onSubmit={(e) => {
                        e.preventDefault();
                        loginWithPassword(email, password);
                    }}>
                        <input value={email} onChange={(e) => setEmail(e.target.value)} placeholder="Email" />
                        <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} placeholder="Password" />
                        <button type="submit">Login</button>
                    </form>
                </div>
            </section>
        </>
    );
};

export default Login;