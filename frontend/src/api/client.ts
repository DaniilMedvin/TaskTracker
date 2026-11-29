import axios from 'axios'

export const api = axios.create({
  baseURL: '/api',
  // Массивы как tagIds=1&tagIds=2, иначе ASP.NET не свяжет tagIds[]=1
  paramsSerializer: { indexes: null },
})
