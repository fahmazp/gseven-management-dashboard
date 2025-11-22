import { useEffect, useState } from "react";

export default function useFetch(fn) {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fn().then(res => {
      setData(res.data);
      setLoading(false);
    });
  }, []);

  return { data, loading };
}
