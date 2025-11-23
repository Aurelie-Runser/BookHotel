import { ref } from 'vue';

const isLogin = ref(!!localStorage.getItem('token'));
const userRole = ref(localStorage.getItem('role'));

export function useAuth() {

  const updateLoginStatus = () => {
    isLogin.value = !!localStorage.getItem('token');
    userRole.value = localStorage.getItem('role');
  };

  const logout = (router: any) => {
    localStorage.removeItem('token')
    localStorage.removeItem('role')
    updateLoginStatus()
    router.push('/login')
}

  return { isLogin, userRole, updateLoginStatus, logout };
}
